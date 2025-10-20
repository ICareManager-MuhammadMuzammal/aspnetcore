namespace AttendanceAdjustmentPOC.Examples;

using AttendanceAdjustmentPOC.Models;
using AttendanceAdjustmentPOC.Services;

/// <summary>
/// Example usage scenarios for the Attendance Adjustment system
/// Demonstrates common workflows and use cases
/// </summary>
public class UsageExamples
{
    private readonly IAttendanceAdjustmentService _service;

    public UsageExamples(IAttendanceAdjustmentService service)
    {
        _service = service;
    }

    /// <summary>
    /// Scenario 1: Employee forgot to clock in
    /// Most common adjustment type in T&A systems
    /// </summary>
    public async Task Example1_MissingPunchInAsync()
    {
        Console.WriteLine("=== Example 1: Missing Punch-In ===");
        Console.WriteLine("Scenario: Employee John forgot to clock in this morning");
        Console.WriteLine();

        // Step 1: Employee submits adjustment request
        Console.WriteLine("Step 1: John submits adjustment request");
        var adjustment = await _service.SubmitAdjustmentRequestAsync(
            employeeId: 101,
            attendanceRecordId: 1001,
            adjustmentType: AdjustmentType.MissingPunchIn,
            reason: "Forgot to clock in due to emergency meeting. Meeting started at 8 AM sharp.",
            requestedPunchIn: DateTime.Parse("2024-01-15 08:00:00"),
            requestedPunchOut: null,
            supportingDocuments: new List<string> { "meeting-invite-email.pdf" });

        Console.WriteLine($"✓ Adjustment #{adjustment.Id} created");
        Console.WriteLine($"  Status: {adjustment.Status}");
        Console.WriteLine($"  Requested at: {adjustment.RequestedAt}");
        Console.WriteLine();

        // Step 2: Manager reviews and approves
        Console.WriteLine("Step 2: Manager Sarah reviews the request");
        var approved = await _service.ApproveAdjustmentAsync(
            adjustmentId: adjustment.Id,
            managerId: 201,
            managerComments: "Verified with calendar. Emergency meeting confirmed. Approved.");

        Console.WriteLine($"✓ Adjustment approved by manager");
        Console.WriteLine($"  Reviewed at: {approved.ReviewedAt}");
        Console.WriteLine($"  Manager comments: {approved.ManagerComments}");
        Console.WriteLine();

        // Step 3: View audit trail
        Console.WriteLine("Step 3: View complete audit trail");
        var auditLogs = await _service.GetAdjustmentAuditTrailAsync(adjustment.Id);
        foreach (var log in auditLogs)
        {
            Console.WriteLine($"  [{log.Timestamp:yyyy-MM-dd HH:mm:ss}] {log.UserName} ({log.UserRole}): {log.Description}");
        }
    }

    /// <summary>
    /// Scenario 2: Device malfunction caused incorrect time
    /// </summary>
    public async Task Example2_DeviceErrorAsync()
    {
        Console.WriteLine("=== Example 2: Device Error ===");
        Console.WriteLine("Scenario: Time clock device malfunctioned, recorded wrong time");
        Console.WriteLine();

        var adjustment = await _service.SubmitAdjustmentRequestAsync(
            employeeId: 102,
            attendanceRecordId: 1002,
            adjustmentType: AdjustmentType.DeviceError,
            reason: "Time clock at entrance B was showing 7:30 AM when I clocked in, but actual time was 8:00 AM. Device has been reported to IT.",
            requestedPunchIn: DateTime.Parse("2024-01-15 08:00:00"),
            requestedPunchOut: DateTime.Parse("2024-01-15 17:00:00"),
            supportingDocuments: new List<string> { "it-ticket-12345.pdf", "device-error-photo.jpg" });

        Console.WriteLine($"✓ Device error adjustment created");
        Console.WriteLine($"  Original Punch-In: {adjustment.OriginalPunchIn}");
        Console.WriteLine($"  Requested Punch-In: {adjustment.RequestedPunchIn}");
        Console.WriteLine($"  Time difference: 30 minutes");
        Console.WriteLine($"  Supporting docs: {adjustment.SupportingDocuments.Count}");
    }

    /// <summary>
    /// Scenario 3: Both punches missing (full day)
    /// </summary>
    public async Task Example3_BothPunchesMissingAsync()
    {
        Console.WriteLine("=== Example 3: Both Punches Missing ===");
        Console.WriteLine("Scenario: Employee was sick, forgot to submit time off request");
        Console.WriteLine();

        var adjustment = await _service.SubmitAdjustmentRequestAsync(
            employeeId: 103,
            attendanceRecordId: 1003,
            adjustmentType: AdjustmentType.BothPunchesMissing,
            reason: "I was sick and forgot to clock in/out. Worked from home but didn't access the system.",
            requestedPunchIn: DateTime.Parse("2024-01-15 09:00:00"),
            requestedPunchOut: DateTime.Parse("2024-01-15 18:00:00"),
            supportingDocuments: new List<string> { "email-to-manager.pdf", "work-completed-proof.pdf" });

        Console.WriteLine($"✓ Full day adjustment requested");
        Console.WriteLine($"  Requested hours: 9 hours");
        Console.WriteLine($"  Adjustment type: {adjustment.AdjustmentType}");
    }

    /// <summary>
    /// Scenario 4: Manager rejection workflow
    /// </summary>
    public async Task Example4_RejectionWorkflowAsync()
    {
        Console.WriteLine("=== Example 4: Rejection Workflow ===");
        Console.WriteLine("Scenario: Insufficient evidence for adjustment");
        Console.WriteLine();

        // Step 1: Employee submits request without documentation
        var adjustment = await _service.SubmitAdjustmentRequestAsync(
            employeeId: 104,
            attendanceRecordId: 1004,
            adjustmentType: AdjustmentType.MissingPunchOut,
            reason: "Forgot to clock out",
            requestedPunchIn: null,
            requestedPunchOut: DateTime.Parse("2024-01-15 17:00:00"));

        Console.WriteLine($"✓ Adjustment submitted without supporting docs");

        // Step 2: Manager rejects
        var rejected = await _service.RejectAdjustmentAsync(
            adjustmentId: adjustment.Id,
            managerId: 201,
            rejectionReason: "No supporting documentation provided. Please resubmit with email/calendar evidence.");

        Console.WriteLine($"✗ Adjustment rejected");
        Console.WriteLine($"  Rejection reason: {rejected.ManagerComments}");
        Console.WriteLine($"  Employee can resubmit with documentation");
    }

    /// <summary>
    /// Scenario 5: Detecting missing punches across organization
    /// </summary>
    public async Task Example5_DetectMissingPunchesAsync()
    {
        Console.WriteLine("=== Example 5: Detect Missing Punches ===");
        Console.WriteLine("Scenario: HR runs daily report to find incomplete records");
        Console.WriteLine();

        var startDate = DateTime.Today.AddDays(-7);
        var endDate = DateTime.Today;

        var missingPunches = await _service.DetectMissingPunchesAsync(startDate, endDate);

        Console.WriteLine($"Found {missingPunches.Count} records with missing punches:");
        foreach (var record in missingPunches)
        {
            Console.WriteLine($"  • Employee {record.EmployeeName} on {record.WorkDate}");
            if (record.PunchIn == null)
                Console.WriteLine($"    - Missing punch-in");
            if (record.PunchOut == null)
                Console.WriteLine($"    - Missing punch-out");
        }
        Console.WriteLine();
        Console.WriteLine("System can auto-generate adjustment requests for these");
    }

    /// <summary>
    /// Scenario 6: Get manager's pending queue
    /// </summary>
    public async Task Example6_ManagerPendingQueueAsync()
    {
        Console.WriteLine("=== Example 6: Manager Pending Queue ===");
        Console.WriteLine("Scenario: Manager logs in to review pending adjustments");
        Console.WriteLine();

        var managerId = 201;
        var pendingAdjustments = await _service.GetPendingAdjustmentsForManagerAsync(managerId);

        Console.WriteLine($"Manager has {pendingAdjustments.Count} pending adjustments:");
        foreach (var adj in pendingAdjustments)
        {
            Console.WriteLine($"\n  Adjustment #{adj.Id}");
            Console.WriteLine($"  Employee: {adj.RequestedByEmployeeName}");
            Console.WriteLine($"  Type: {adj.AdjustmentType}");
            Console.WriteLine($"  Requested: {adj.RequestedAt:yyyy-MM-dd HH:mm}");
            Console.WriteLine($"  Reason: {adj.Reason}");
            Console.WriteLine($"  Docs: {adj.SupportingDocuments.Count}");
        }

        Console.WriteLine("\n✓ Manager can bulk review and approve/reject");
    }

    /// <summary>
    /// Scenario 7: Employee cancels their own request
    /// </summary>
    public async Task Example7_EmployeeCancellationAsync()
    {
        Console.WriteLine("=== Example 7: Employee Cancellation ===");
        Console.WriteLine("Scenario: Employee realizes they made a mistake in request");
        Console.WriteLine();

        // Submit request
        var adjustment = await _service.SubmitAdjustmentRequestAsync(
            employeeId: 105,
            attendanceRecordId: 1005,
            adjustmentType: AdjustmentType.IncorrectPunchIn,
            reason: "Wrong time recorded",
            requestedPunchIn: DateTime.Parse("2024-01-15 08:00:00"),
            requestedPunchOut: null);

        Console.WriteLine($"✓ Adjustment #{adjustment.Id} submitted");

        // Employee realizes mistake and cancels
        var cancelled = await _service.CancelAdjustmentRequestAsync(
            adjustmentId: adjustment.Id,
            employeeId: 105);

        Console.WriteLine($"✗ Adjustment cancelled by employee");
        Console.WriteLine($"  Status: {cancelled.Status}");
        Console.WriteLine($"  Employee can submit corrected request");
    }

    /// <summary>
    /// Scenario 8: Generate adjustment statistics report
    /// </summary>
    public async Task Example8_AdjustmentStatisticsAsync()
    {
        Console.WriteLine("=== Example 8: Adjustment Statistics ===");
        Console.WriteLine("Scenario: HR generates monthly adjustment report");
        Console.WriteLine();

        var startDate = new DateTime(2024, 1, 1);
        var endDate = new DateTime(2024, 1, 31);

        var stats = await _service.GetAdjustmentStatisticsAsync(startDate, endDate);

        Console.WriteLine("January 2024 Adjustment Report:");
        Console.WriteLine($"  Total Adjustments: {stats.TotalAdjustments}");
        Console.WriteLine($"  Pending: {stats.PendingAdjustments}");
        Console.WriteLine($"  Approved: {stats.ApprovedAdjustments}");
        Console.WriteLine($"  Rejected: {stats.RejectedAdjustments}");
        Console.WriteLine($"  Avg Approval Time: {stats.AverageApprovalTimeHours:F2} hours");
        Console.WriteLine();

        Console.WriteLine("Adjustments by Type:");
        foreach (var kvp in stats.AdjustmentsByType)
        {
            Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
        }
        Console.WriteLine();

        Console.WriteLine("Top Reasons:");
        foreach (var reason in stats.TopReasons)
        {
            Console.WriteLine($"  {reason.Type}: {reason.Count} ({reason.Percentage:F1}%)");
        }
    }

    /// <summary>
    /// Scenario 9: GPS discrepancy adjustment
    /// </summary>
    public async Task Example9_GpsDiscrepancyAsync()
    {
        Console.WriteLine("=== Example 9: GPS Discrepancy ===");
        Console.WriteLine("Scenario: Mobile punch shows wrong location due to GPS error");
        Console.WriteLine();

        var adjustment = await _service.SubmitAdjustmentRequestAsync(
            employeeId: 106,
            attendanceRecordId: 1006,
            adjustmentType: AdjustmentType.GpsDiscrepancy,
            reason: "GPS showed I was 2 blocks away, but I was at the correct office location. Phone GPS was acting up.",
            requestedPunchIn: DateTime.Parse("2024-01-15 08:30:00"),
            requestedPunchOut: DateTime.Parse("2024-01-15 17:30:00"),
            supportingDocuments: new List<string> { "badge-scan-log.pdf", "wifi-connection-proof.pdf" });

        Console.WriteLine($"✓ GPS discrepancy adjustment created");
        Console.WriteLine($"  Supporting evidence: Badge scan + WiFi logs");
        Console.WriteLine($"  This helps verify actual location despite GPS error");
    }

    /// <summary>
    /// Scenario 10: View employee adjustment history
    /// </summary>
    public async Task Example10_EmployeeHistoryAsync()
    {
        Console.WriteLine("=== Example 10: Employee Adjustment History ===");
        Console.WriteLine("Scenario: Employee wants to review their past adjustments");
        Console.WriteLine();

        var employeeId = 101;
        var fromDate = DateTime.Today.AddMonths(-3);
        var toDate = DateTime.Today;

        var history = await _service.GetEmployeeAdjustmentHistoryAsync(employeeId, fromDate, toDate);

        Console.WriteLine($"Adjustment history for last 3 months ({history.Count} records):");
        foreach (var adj in history)
        {
            Console.WriteLine($"\n  Date: {adj.RequestedAt:yyyy-MM-dd}");
            Console.WriteLine($"  Type: {adj.AdjustmentType}");
            Console.WriteLine($"  Status: {adj.Status}");
            Console.WriteLine($"  Reason: {adj.Reason}");
            if (adj.ReviewedByManagerName != null)
            {
                Console.WriteLine($"  Reviewed by: {adj.ReviewedByManagerName}");
            }
        }

        Console.WriteLine("\n✓ Complete transparency for employees");
    }

    /// <summary>
    /// Run all examples
    /// </summary>
    public async Task RunAllExamplesAsync()
    {
        await Example1_MissingPunchInAsync();
        Console.WriteLine("\n" + new string('=', 60) + "\n");

        await Example2_DeviceErrorAsync();
        Console.WriteLine("\n" + new string('=', 60) + "\n");

        await Example3_BothPunchesMissingAsync();
        Console.WriteLine("\n" + new string('=', 60) + "\n");

        await Example4_RejectionWorkflowAsync();
        Console.WriteLine("\n" + new string('=', 60) + "\n");

        await Example5_DetectMissingPunchesAsync();
        Console.WriteLine("\n" + new string('=', 60) + "\n");

        await Example6_ManagerPendingQueueAsync();
        Console.WriteLine("\n" + new string('=', 60) + "\n");

        await Example7_EmployeeCancellationAsync();
        Console.WriteLine("\n" + new string('=', 60) + "\n");

        await Example8_AdjustmentStatisticsAsync();
        Console.WriteLine("\n" + new string('=', 60) + "\n");

        await Example9_GpsDiscrepancyAsync();
        Console.WriteLine("\n" + new string('=', 60) + "\n");

        await Example10_EmployeeHistoryAsync();
    }
}
