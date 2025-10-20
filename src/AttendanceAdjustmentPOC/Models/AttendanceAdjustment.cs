namespace AttendanceAdjustmentPOC.Models;

/// <summary>
/// Represents an adjustment request for an attendance record
/// Based on common patterns from UKG, ADP, and Buddy Punch systems
/// </summary>
public class AttendanceAdjustment
{
    public int Id { get; set; }

    /// <summary>
    /// Reference to the original attendance record
    /// </summary>
    public int AttendanceRecordId { get; set; }

    public AttendanceRecord? AttendanceRecord { get; set; }

    /// <summary>
    /// Employee who requested the adjustment
    /// </summary>
    public int RequestedByEmployeeId { get; set; }

    public string RequestedByEmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// Type of adjustment being requested
    /// </summary>
    public AdjustmentType AdjustmentType { get; set; }

    /// <summary>
    /// Reason/justification for the adjustment
    /// </summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// Original punch-in time (before adjustment)
    /// </summary>
    public DateTime? OriginalPunchIn { get; set; }

    /// <summary>
    /// Original punch-out time (before adjustment)
    /// </summary>
    public DateTime? OriginalPunchOut { get; set; }

    /// <summary>
    /// Requested/corrected punch-in time
    /// </summary>
    public DateTime? RequestedPunchIn { get; set; }

    /// <summary>
    /// Requested/corrected punch-out time
    /// </summary>
    public DateTime? RequestedPunchOut { get; set; }

    /// <summary>
    /// Current status of the adjustment request
    /// </summary>
    public AdjustmentStatus Status { get; set; }

    /// <summary>
    /// Manager/approver who reviewed the adjustment
    /// </summary>
    public int? ReviewedByManagerId { get; set; }

    public string? ReviewedByManagerName { get; set; }

    /// <summary>
    /// Manager's comments on approval/rejection
    /// </summary>
    public string? ManagerComments { get; set; }

    /// <summary>
    /// When the adjustment was requested
    /// </summary>
    public DateTime RequestedAt { get; set; }

    /// <summary>
    /// When the adjustment was reviewed/processed
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// Audit trail - tracks all changes
    /// </summary>
    public List<AdjustmentAuditLog> AuditLogs { get; set; } = new();

    /// <summary>
    /// Supporting documents or evidence (file paths/URLs)
    /// </summary>
    public List<string> SupportingDocuments { get; set; } = new();
}

/// <summary>
/// Types of adjustments supported by the system
/// Based on industry standards from major T&A systems
/// </summary>
public enum AdjustmentType
{
    MissingPunchIn,      // Employee forgot to clock in
    MissingPunchOut,     // Employee forgot to clock out
    IncorrectPunchIn,    // Wrong clock-in time recorded
    IncorrectPunchOut,   // Wrong clock-out time recorded
    BothPunchesMissing,  // Both punches missing for the day
    TimeCorrection,      // General time correction
    DeviceError,         // Time clock device malfunction
    SystemError,         // System/technical issue
    ManualEntry,         // Manual time entry by manager
    OvertimeAdjustment,  // Overtime hours adjustment
    BreakTimeAdjustment, // Break time correction
    GpsDiscrepancy       // GPS location mismatch correction
}

/// <summary>
/// Status of an adjustment request through its workflow
/// </summary>
public enum AdjustmentStatus
{
    PendingReview,      // Submitted, waiting for manager review
    ManagerApproved,    // Manager approved the adjustment
    ManagerRejected,    // Manager rejected the adjustment
    HRApproved,         // HR department approved (if required)
    HRRejected,         // HR department rejected
    Applied,            // Adjustment applied to attendance record
    Cancelled,          // Request cancelled by employee
    Expired             // Request expired without action
}
