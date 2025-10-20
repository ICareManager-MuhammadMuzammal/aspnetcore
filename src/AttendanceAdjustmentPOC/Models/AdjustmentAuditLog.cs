namespace AttendanceAdjustmentPOC.Models;

/// <summary>
/// Audit trail for tracking all changes to adjustments
/// Critical for compliance and accountability (based on ADP and UKG patterns)
/// </summary>
public class AdjustmentAuditLog
{
    public int Id { get; set; }

    public int AttendanceAdjustmentId { get; set; }

    /// <summary>
    /// User who performed the action
    /// </summary>
    public int UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// Role of the user (Employee, Manager, HR Admin)
    /// </summary>
    public string UserRole { get; set; } = string.Empty;

    /// <summary>
    /// Action performed
    /// </summary>
    public AuditAction Action { get; set; }

    /// <summary>
    /// Detailed description of what changed
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Previous status before this action
    /// </summary>
    public string? PreviousStatus { get; set; }

    /// <summary>
    /// New status after this action
    /// </summary>
    public string? NewStatus { get; set; }

    /// <summary>
    /// Previous values (JSON serialized)
    /// </summary>
    public string? PreviousValues { get; set; }

    /// <summary>
    /// New values (JSON serialized)
    /// </summary>
    public string? NewValues { get; set; }

    /// <summary>
    /// IP address of the user
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// User agent (browser/device info)
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// When this action occurred
    /// </summary>
    public DateTime Timestamp { get; set; }
}

/// <summary>
/// Types of audit actions
/// </summary>
public enum AuditAction
{
    Created,           // Adjustment request created
    Submitted,         // Submitted for approval
    Approved,          // Approved by manager
    Rejected,          // Rejected by manager
    Modified,          // Modified after creation
    Cancelled,         // Cancelled by employee
    Applied,           // Applied to attendance record
    Commented,         // Comment added
    DocumentAttached,  // Supporting document attached
    Escalated,         // Escalated to higher authority
    Reassigned         // Reassigned to different approver
}
