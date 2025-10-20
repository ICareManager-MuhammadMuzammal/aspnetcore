namespace AttendanceAdjustmentPOC.Services;

using AttendanceAdjustmentPOC.Models;
using System.Text.Json;

/// <summary>
/// Implementation of attendance adjustment service
/// This is a POC demonstrating the workflow patterns used in enterprise T&A systems
/// </summary>
public class AttendanceAdjustmentService : IAttendanceAdjustmentService
{
    // In a real implementation, these would be repositories/DbContext
    private readonly List<AttendanceRecord> _attendanceRecords = new();
    private readonly List<AttendanceAdjustment> _adjustments = new();
    private readonly List<AdjustmentAuditLog> _auditLogs = new();

    public async Task<AttendanceAdjustment> SubmitAdjustmentRequestAsync(
        int employeeId,
        int attendanceRecordId,
        AdjustmentType adjustmentType,
        string reason,
        DateTime? requestedPunchIn,
        DateTime? requestedPunchOut,
        List<string>? supportingDocuments = null)
    {
        // Validate the request
        var attendanceRecord = _attendanceRecords.FirstOrDefault(a => a.Id == attendanceRecordId);
        if (attendanceRecord == null)
        {
            throw new InvalidOperationException("Attendance record not found");
        }

        // Create the adjustment request
        var adjustment = new AttendanceAdjustment
        {
            Id = _adjustments.Count + 1,
            AttendanceRecordId = attendanceRecordId,
            AttendanceRecord = attendanceRecord,
            RequestedByEmployeeId = employeeId,
            RequestedByEmployeeName = attendanceRecord.EmployeeName,
            AdjustmentType = adjustmentType,
            Reason = reason,
            OriginalPunchIn = attendanceRecord.PunchIn,
            OriginalPunchOut = attendanceRecord.PunchOut,
            RequestedPunchIn = requestedPunchIn,
            RequestedPunchOut = requestedPunchOut,
            Status = AdjustmentStatus.PendingReview,
            RequestedAt = DateTime.UtcNow,
            SupportingDocuments = supportingDocuments ?? new List<string>()
        };

        _adjustments.Add(adjustment);

        // Update attendance record status
        attendanceRecord.Status = AttendanceStatus.PendingAdjustment;

        // Create audit log
        await CreateAuditLogAsync(adjustment.Id, employeeId, attendanceRecord.EmployeeName,
            "Employee", AuditAction.Created,
            $"Adjustment request created for {adjustmentType}");

        // In real system: Send notification to manager
        await SendNotificationToManagerAsync(adjustment);

        return await Task.FromResult(adjustment);
    }

    public async Task<AttendanceAdjustment> ApproveAdjustmentAsync(
        int adjustmentId,
        int managerId,
        string managerComments)
    {
        var adjustment = _adjustments.FirstOrDefault(a => a.Id == adjustmentId);
        if (adjustment == null)
        {
            throw new InvalidOperationException("Adjustment not found");
        }

        if (adjustment.Status != AdjustmentStatus.PendingReview)
        {
            throw new InvalidOperationException("Adjustment is not in pending review status");
        }

        var previousStatus = adjustment.Status;

        // Update adjustment
        adjustment.Status = AdjustmentStatus.ManagerApproved;
        adjustment.ReviewedByManagerId = managerId;
        adjustment.ReviewedByManagerName = $"Manager-{managerId}"; // In real system, fetch from user service
        adjustment.ManagerComments = managerComments;
        adjustment.ReviewedAt = DateTime.UtcNow;

        // Create audit log
        await CreateAuditLogAsync(adjustmentId, managerId, adjustment.ReviewedByManagerName,
            "Manager", AuditAction.Approved,
            $"Adjustment approved by manager: {managerComments}",
            previousStatus.ToString(),
            adjustment.Status.ToString());

        // Apply the adjustment to the attendance record
        await ApplyAdjustmentToAttendanceRecordAsync(adjustmentId);

        // In real system: Send notification to employee
        await SendNotificationToEmployeeAsync(adjustment, isApproved: true);

        return await Task.FromResult(adjustment);
    }

    public async Task<AttendanceAdjustment> RejectAdjustmentAsync(
        int adjustmentId,
        int managerId,
        string rejectionReason)
    {
        var adjustment = _adjustments.FirstOrDefault(a => a.Id == adjustmentId);
        if (adjustment == null)
        {
            throw new InvalidOperationException("Adjustment not found");
        }

        if (adjustment.Status != AdjustmentStatus.PendingReview)
        {
            throw new InvalidOperationException("Adjustment is not in pending review status");
        }

        var previousStatus = adjustment.Status;

        // Update adjustment
        adjustment.Status = AdjustmentStatus.ManagerRejected;
        adjustment.ReviewedByManagerId = managerId;
        adjustment.ReviewedByManagerName = $"Manager-{managerId}";
        adjustment.ManagerComments = rejectionReason;
        adjustment.ReviewedAt = DateTime.UtcNow;

        // Update attendance record status back to pending
        if (adjustment.AttendanceRecord != null)
        {
            adjustment.AttendanceRecord.Status = AttendanceStatus.Pending;
        }

        // Create audit log
        await CreateAuditLogAsync(adjustmentId, managerId, adjustment.ReviewedByManagerName,
            "Manager", AuditAction.Rejected,
            $"Adjustment rejected by manager: {rejectionReason}",
            previousStatus.ToString(),
            adjustment.Status.ToString());

        // In real system: Send notification to employee
        await SendNotificationToEmployeeAsync(adjustment, isApproved: false);

        return await Task.FromResult(adjustment);
    }

    public async Task<List<AttendanceAdjustment>> GetPendingAdjustmentsForManagerAsync(
        int managerId)
    {
        // In real system: filter by manager's team/department
        var pendingAdjustments = _adjustments
            .Where(a => a.Status == AdjustmentStatus.PendingReview)
            .OrderBy(a => a.RequestedAt)
            .ToList();

        return await Task.FromResult(pendingAdjustments);
    }

    public async Task<List<AttendanceAdjustment>> GetEmployeeAdjustmentHistoryAsync(
        int employeeId,
        DateTime? fromDate = null,
        DateTime? toDate = null)
    {
        var query = _adjustments.Where(a => a.RequestedByEmployeeId == employeeId);

        if (fromDate.HasValue)
        {
            query = query.Where(a => a.RequestedAt >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(a => a.RequestedAt <= toDate.Value);
        }

        var history = query.OrderByDescending(a => a.RequestedAt).ToList();

        return await Task.FromResult(history);
    }

    public async Task<List<AdjustmentAuditLog>> GetAdjustmentAuditTrailAsync(
        int adjustmentId)
    {
        var auditLogs = _auditLogs
            .Where(a => a.AttendanceAdjustmentId == adjustmentId)
            .OrderBy(a => a.Timestamp)
            .ToList();

        return await Task.FromResult(auditLogs);
    }

    public async Task<List<AttendanceRecord>> DetectMissingPunchesAsync(
        DateTime startDate,
        DateTime endDate)
    {
        var missingPunches = _attendanceRecords
            .Where(a => a.WorkDate >= DateOnly.FromDateTime(startDate) &&
                       a.WorkDate <= DateOnly.FromDateTime(endDate) &&
                       a.HasMissingPunch)
            .ToList();

        return await Task.FromResult(missingPunches);
    }

    public async Task ApplyAdjustmentToAttendanceRecordAsync(int adjustmentId)
    {
        var adjustment = _adjustments.FirstOrDefault(a => a.Id == adjustmentId);
        if (adjustment == null)
        {
            throw new InvalidOperationException("Adjustment not found");
        }

        if (adjustment.Status != AdjustmentStatus.ManagerApproved)
        {
            throw new InvalidOperationException("Adjustment must be approved before applying");
        }

        var attendanceRecord = _attendanceRecords.FirstOrDefault(a => a.Id == adjustment.AttendanceRecordId);
        if (attendanceRecord == null)
        {
            throw new InvalidOperationException("Attendance record not found");
        }

        // Apply the changes
        attendanceRecord.PunchIn = adjustment.RequestedPunchIn;
        attendanceRecord.PunchOut = adjustment.RequestedPunchOut;
        attendanceRecord.Status = AttendanceStatus.Adjusted;
        attendanceRecord.ModifiedAt = DateTime.UtcNow;

        // Calculate total hours
        if (attendanceRecord.PunchIn.HasValue && attendanceRecord.PunchOut.HasValue)
        {
            var timeSpan = attendanceRecord.PunchOut.Value - attendanceRecord.PunchIn.Value;
            attendanceRecord.TotalHours = (decimal)timeSpan.TotalHours;
        }

        // Update adjustment status
        adjustment.Status = AdjustmentStatus.Applied;

        // Add adjustment to record's adjustment list
        attendanceRecord.Adjustments.Add(adjustment);

        // Create audit log
        await CreateAuditLogAsync(adjustmentId, adjustment.ReviewedByManagerId ?? 0,
            "System", "System", AuditAction.Applied,
            "Adjustment applied to attendance record");

        await Task.CompletedTask;
    }

    public async Task<AttendanceAdjustment> CancelAdjustmentRequestAsync(
        int adjustmentId,
        int employeeId)
    {
        var adjustment = _adjustments.FirstOrDefault(a => a.Id == adjustmentId);
        if (adjustment == null)
        {
            throw new InvalidOperationException("Adjustment not found");
        }

        if (adjustment.RequestedByEmployeeId != employeeId)
        {
            throw new UnauthorizedAccessException("Employee can only cancel their own adjustments");
        }

        if (adjustment.Status != AdjustmentStatus.PendingReview)
        {
            throw new InvalidOperationException("Can only cancel pending adjustments");
        }

        var previousStatus = adjustment.Status;
        adjustment.Status = AdjustmentStatus.Cancelled;

        // Update attendance record status
        if (adjustment.AttendanceRecord != null)
        {
            adjustment.AttendanceRecord.Status = AttendanceStatus.Pending;
        }

        // Create audit log
        await CreateAuditLogAsync(adjustmentId, employeeId, adjustment.RequestedByEmployeeName,
            "Employee", AuditAction.Cancelled,
            "Adjustment request cancelled by employee",
            previousStatus.ToString(),
            adjustment.Status.ToString());

        return await Task.FromResult(adjustment);
    }

    public async Task<AdjustmentStatistics> GetAdjustmentStatisticsAsync(
        DateTime startDate,
        DateTime endDate,
        int? departmentId = null)
    {
        var adjustmentsInRange = _adjustments
            .Where(a => a.RequestedAt >= startDate && a.RequestedAt <= endDate)
            .ToList();

        var statistics = new AdjustmentStatistics
        {
            TotalAdjustments = adjustmentsInRange.Count,
            PendingAdjustments = adjustmentsInRange.Count(a => a.Status == AdjustmentStatus.PendingReview),
            ApprovedAdjustments = adjustmentsInRange.Count(a => a.Status == AdjustmentStatus.ManagerApproved || a.Status == AdjustmentStatus.Applied),
            RejectedAdjustments = adjustmentsInRange.Count(a => a.Status == AdjustmentStatus.ManagerRejected),
            AdjustmentsByType = adjustmentsInRange
                .GroupBy(a => a.AdjustmentType)
                .ToDictionary(g => g.Key, g => g.Count()),
            TopReasons = adjustmentsInRange
                .GroupBy(a => a.AdjustmentType)
                .Select(g => new TopAdjustmentReason
                {
                    Type = g.Key,
                    Count = g.Count(),
                    Percentage = (double)g.Count() / adjustmentsInRange.Count * 100
                })
                .OrderByDescending(r => r.Count)
                .Take(5)
                .ToList()
        };

        // Calculate average approval time
        var approvedAdjustments = adjustmentsInRange
            .Where(a => a.ReviewedAt.HasValue)
            .ToList();

        if (approvedAdjustments.Any())
        {
            var totalHours = approvedAdjustments
                .Sum(a => (a.ReviewedAt!.Value - a.RequestedAt).TotalHours);
            statistics.AverageApprovalTimeHours = (decimal)(totalHours / approvedAdjustments.Count);
        }

        return await Task.FromResult(statistics);
    }

    // Helper methods
    private async Task CreateAuditLogAsync(
        int adjustmentId,
        int userId,
        string userName,
        string userRole,
        AuditAction action,
        string description,
        string? previousStatus = null,
        string? newStatus = null)
    {
        var auditLog = new AdjustmentAuditLog
        {
            Id = _auditLogs.Count + 1,
            AttendanceAdjustmentId = adjustmentId,
            UserId = userId,
            UserName = userName,
            UserRole = userRole,
            Action = action,
            Description = description,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            Timestamp = DateTime.UtcNow
        };

        _auditLogs.Add(auditLog);

        await Task.CompletedTask;
    }

    private async Task SendNotificationToManagerAsync(AttendanceAdjustment adjustment)
    {
        // In real system: Send email/push notification to manager
        Console.WriteLine($"[NOTIFICATION] Manager notified of new adjustment request: {adjustment.Id}");
        await Task.CompletedTask;
    }

    private async Task SendNotificationToEmployeeAsync(AttendanceAdjustment adjustment, bool isApproved)
    {
        // In real system: Send email/push notification to employee
        var status = isApproved ? "approved" : "rejected";
        Console.WriteLine($"[NOTIFICATION] Employee {adjustment.RequestedByEmployeeName} notified: Adjustment {status}");
        await Task.CompletedTask;
    }
}
