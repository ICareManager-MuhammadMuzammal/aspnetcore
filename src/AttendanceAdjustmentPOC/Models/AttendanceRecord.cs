namespace AttendanceAdjustmentPOC.Models;

/// <summary>
/// Represents a single attendance record (punch in/out)
/// </summary>
public class AttendanceRecord
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public string EmployeeName { get; set; } = string.Empty;

    /// <summary>
    /// Clock-in timestamp
    /// </summary>
    public DateTime? PunchIn { get; set; }

    /// <summary>
    /// Clock-out timestamp
    /// </summary>
    public DateTime? PunchOut { get; set; }

    /// <summary>
    /// Work date for this attendance record
    /// </summary>
    public DateOnly WorkDate { get; set; }

    /// <summary>
    /// Location/Device ID where punch was recorded
    /// </summary>
    public string? DeviceId { get; set; }

    /// <summary>
    /// GPS coordinates if mobile punch
    /// </summary>
    public string? GpsCoordinates { get; set; }

    /// <summary>
    /// Total hours worked (calculated)
    /// </summary>
    public decimal TotalHours { get; set; }

    /// <summary>
    /// Indicates if this record has missing punches
    /// </summary>
    public bool HasMissingPunch => PunchIn == null || PunchOut == null;

    /// <summary>
    /// Status of the record (e.g., Pending, Approved, Adjusted)
    /// </summary>
    public AttendanceStatus Status { get; set; }

    /// <summary>
    /// Collection of adjustments applied to this record
    /// </summary>
    public List<AttendanceAdjustment> Adjustments { get; set; } = new();

    public DateTime CreatedAt { get; set; }

    public DateTime? ModifiedAt { get; set; }

    public string? Notes { get; set; }
}

/// <summary>
/// Status of an attendance record
/// </summary>
public enum AttendanceStatus
{
    Pending,        // Initial punch, not yet approved
    Approved,       // Manager approved the record
    Adjusted,       // Has been adjusted/corrected
    Rejected,       // Manager rejected
    PendingAdjustment  // Adjustment request pending
}
