namespace AttendanceAdjustmentPOC.DTOs;

using AttendanceAdjustmentPOC.Models;

/// <summary>
/// DTO for creating an adjustment request
/// </summary>
public class CreateAdjustmentRequestDto
{
    public int EmployeeId { get; set; }
    public int AttendanceRecordId { get; set; }
    public AdjustmentType AdjustmentType { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime? RequestedPunchIn { get; set; }
    public DateTime? RequestedPunchOut { get; set; }
    public List<string>? SupportingDocuments { get; set; }
}

/// <summary>
/// DTO for approving/rejecting an adjustment
/// </summary>
public class ReviewAdjustmentDto
{
    public int ManagerId { get; set; }
    public string Comments { get; set; } = string.Empty;
}

/// <summary>
/// DTO for adjustment response
/// </summary>
public class AdjustmentResponseDto
{
    public int Id { get; set; }
    public int AttendanceRecordId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public AdjustmentType AdjustmentType { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime? OriginalPunchIn { get; set; }
    public DateTime? OriginalPunchOut { get; set; }
    public DateTime? RequestedPunchIn { get; set; }
    public DateTime? RequestedPunchOut { get; set; }
    public AdjustmentStatus Status { get; set; }
    public string? ReviewedByManagerName { get; set; }
    public string? ManagerComments { get; set; }
    public DateTime RequestedAt { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public List<string> SupportingDocuments { get; set; } = new();

    public static AdjustmentResponseDto FromModel(AttendanceAdjustment adjustment)
    {
        return new AdjustmentResponseDto
        {
            Id = adjustment.Id,
            AttendanceRecordId = adjustment.AttendanceRecordId,
            EmployeeName = adjustment.RequestedByEmployeeName,
            AdjustmentType = adjustment.AdjustmentType,
            Reason = adjustment.Reason,
            OriginalPunchIn = adjustment.OriginalPunchIn,
            OriginalPunchOut = adjustment.OriginalPunchOut,
            RequestedPunchIn = adjustment.RequestedPunchIn,
            RequestedPunchOut = adjustment.RequestedPunchOut,
            Status = adjustment.Status,
            ReviewedByManagerName = adjustment.ReviewedByManagerName,
            ManagerComments = adjustment.ManagerComments,
            RequestedAt = adjustment.RequestedAt,
            ReviewedAt = adjustment.ReviewedAt,
            SupportingDocuments = adjustment.SupportingDocuments
        };
    }
}

/// <summary>
/// DTO for attendance record response
/// </summary>
public class AttendanceRecordResponseDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime? PunchIn { get; set; }
    public DateTime? PunchOut { get; set; }
    public DateOnly WorkDate { get; set; }
    public decimal TotalHours { get; set; }
    public bool HasMissingPunch { get; set; }
    public AttendanceStatus Status { get; set; }
    public int AdjustmentCount { get; set; }
    public DateTime CreatedAt { get; set; }

    public static AttendanceRecordResponseDto FromModel(AttendanceRecord record)
    {
        return new AttendanceRecordResponseDto
        {
            Id = record.Id,
            EmployeeId = record.EmployeeId,
            EmployeeName = record.EmployeeName,
            PunchIn = record.PunchIn,
            PunchOut = record.PunchOut,
            WorkDate = record.WorkDate,
            TotalHours = record.TotalHours,
            HasMissingPunch = record.HasMissingPunch,
            Status = record.Status,
            AdjustmentCount = record.Adjustments.Count,
            CreatedAt = record.CreatedAt
        };
    }
}
