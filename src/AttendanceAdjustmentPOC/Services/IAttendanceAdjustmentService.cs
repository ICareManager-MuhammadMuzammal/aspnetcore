namespace AttendanceAdjustmentPOC.Services;

using AttendanceAdjustmentPOC.Models;

/// <summary>
/// Service interface for managing attendance adjustments
/// Implements workflows similar to UKG, ADP, and Buddy Punch systems
/// </summary>
public interface IAttendanceAdjustmentService
{
    /// <summary>
    /// Employee submits an adjustment request
    /// </summary>
    Task<AttendanceAdjustment> SubmitAdjustmentRequestAsync(
        int employeeId,
        int attendanceRecordId,
        AdjustmentType adjustmentType,
        string reason,
        DateTime? requestedPunchIn,
        DateTime? requestedPunchOut,
        List<string>? supportingDocuments = null);

    /// <summary>
    /// Manager reviews and approves an adjustment request
    /// </summary>
    Task<AttendanceAdjustment> ApproveAdjustmentAsync(
        int adjustmentId,
        int managerId,
        string managerComments);

    /// <summary>
    /// Manager rejects an adjustment request
    /// </summary>
    Task<AttendanceAdjustment> RejectAdjustmentAsync(
        int adjustmentId,
        int managerId,
        string rejectionReason);

    /// <summary>
    /// Get all pending adjustments for a manager's team
    /// </summary>
    Task<List<AttendanceAdjustment>> GetPendingAdjustmentsForManagerAsync(
        int managerId);

    /// <summary>
    /// Get adjustment history for an employee
    /// </summary>
    Task<List<AttendanceAdjustment>> GetEmployeeAdjustmentHistoryAsync(
        int employeeId,
        DateTime? fromDate = null,
        DateTime? toDate = null);

    /// <summary>
    /// Get audit trail for a specific adjustment
    /// </summary>
    Task<List<AdjustmentAuditLog>> GetAdjustmentAuditTrailAsync(
        int adjustmentId);

    /// <summary>
    /// Automatically detect and flag missing punches
    /// </summary>
    Task<List<AttendanceRecord>> DetectMissingPunchesAsync(
        DateTime startDate,
        DateTime endDate);

    /// <summary>
    /// Apply approved adjustment to attendance record
    /// </summary>
    Task ApplyAdjustmentToAttendanceRecordAsync(
        int adjustmentId);

    /// <summary>
    /// Cancel an adjustment request (by employee before approval)
    /// </summary>
    Task<AttendanceAdjustment> CancelAdjustmentRequestAsync(
        int adjustmentId,
        int employeeId);

    /// <summary>
    /// Get adjustment statistics for reporting
    /// </summary>
    Task<AdjustmentStatistics> GetAdjustmentStatisticsAsync(
        DateTime startDate,
        DateTime endDate,
        int? departmentId = null);
}

/// <summary>
/// Statistics model for adjustment reporting
/// </summary>
public class AdjustmentStatistics
{
    public int TotalAdjustments { get; set; }
    public int PendingAdjustments { get; set; }
    public int ApprovedAdjustments { get; set; }
    public int RejectedAdjustments { get; set; }
    public Dictionary<AdjustmentType, int> AdjustmentsByType { get; set; } = new();
    public decimal AverageApprovalTimeHours { get; set; }
    public List<TopAdjustmentReason> TopReasons { get; set; } = new();
}

public class TopAdjustmentReason
{
    public AdjustmentType Type { get; set; }
    public int Count { get; set; }
    public double Percentage { get; set; }
}
