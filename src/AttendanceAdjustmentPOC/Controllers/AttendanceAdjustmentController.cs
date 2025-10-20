namespace AttendanceAdjustmentPOC.Controllers;

using AttendanceAdjustmentPOC.DTOs;
using AttendanceAdjustmentPOC.Services;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// API Controller for managing attendance adjustments
/// Demonstrates REST API patterns used in enterprise T&A systems
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AttendanceAdjustmentController : ControllerBase
{
    private readonly IAttendanceAdjustmentService _adjustmentService;

    public AttendanceAdjustmentController(IAttendanceAdjustmentService adjustmentService)
    {
        _adjustmentService = adjustmentService;
    }

    /// <summary>
    /// Submit a new adjustment request
    /// </summary>
    /// <remarks>
    /// Employee submits request to correct attendance record.
    /// Common scenarios:
    /// - Missing punch in/out
    /// - Incorrect time recorded
    /// - Device/system errors
    /// </remarks>
    [HttpPost]
    [ProducesResponseType(typeof(AdjustmentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AdjustmentResponseDto>> SubmitAdjustmentRequest(
        [FromBody] CreateAdjustmentRequestDto request)
    {
        try
        {
            var adjustment = await _adjustmentService.SubmitAdjustmentRequestAsync(
                request.EmployeeId,
                request.AttendanceRecordId,
                request.AdjustmentType,
                request.Reason,
                request.RequestedPunchIn,
                request.RequestedPunchOut,
                request.SupportingDocuments);

            var response = AdjustmentResponseDto.FromModel(adjustment);

            return CreatedAtAction(
                nameof(GetAdjustmentById),
                new { id = adjustment.Id },
                response);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Manager approves an adjustment request
    /// </summary>
    [HttpPost("{id}/approve")]
    [ProducesResponseType(typeof(AdjustmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AdjustmentResponseDto>> ApproveAdjustment(
        int id,
        [FromBody] ReviewAdjustmentDto review)
    {
        try
        {
            var adjustment = await _adjustmentService.ApproveAdjustmentAsync(
                id,
                review.ManagerId,
                review.Comments);

            return Ok(AdjustmentResponseDto.FromModel(adjustment));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Manager rejects an adjustment request
    /// </summary>
    [HttpPost("{id}/reject")]
    [ProducesResponseType(typeof(AdjustmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AdjustmentResponseDto>> RejectAdjustment(
        int id,
        [FromBody] ReviewAdjustmentDto review)
    {
        try
        {
            var adjustment = await _adjustmentService.RejectAdjustmentAsync(
                id,
                review.ManagerId,
                review.Comments);

            return Ok(AdjustmentResponseDto.FromModel(adjustment));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get all pending adjustments for a manager
    /// </summary>
    [HttpGet("pending/manager/{managerId}")]
    [ProducesResponseType(typeof(List<AdjustmentResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AdjustmentResponseDto>>> GetPendingAdjustmentsForManager(
        int managerId)
    {
        var adjustments = await _adjustmentService.GetPendingAdjustmentsForManagerAsync(managerId);
        var response = adjustments.Select(AdjustmentResponseDto.FromModel).ToList();
        return Ok(response);
    }

    /// <summary>
    /// Get adjustment history for an employee
    /// </summary>
    [HttpGet("employee/{employeeId}/history")]
    [ProducesResponseType(typeof(List<AdjustmentResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<AdjustmentResponseDto>>> GetEmployeeAdjustmentHistory(
        int employeeId,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        var adjustments = await _adjustmentService.GetEmployeeAdjustmentHistoryAsync(
            employeeId,
            fromDate,
            toDate);

        var response = adjustments.Select(AdjustmentResponseDto.FromModel).ToList();
        return Ok(response);
    }

    /// <summary>
    /// Get a specific adjustment by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(AdjustmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AdjustmentResponseDto>> GetAdjustmentById(int id)
    {
        // This would query from service/repository
        // For POC, returning placeholder
        return NotFound(new { error = "Implementation needed in service layer" });
    }

    /// <summary>
    /// Cancel a pending adjustment request
    /// </summary>
    [HttpPost("{id}/cancel")]
    [ProducesResponseType(typeof(AdjustmentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AdjustmentResponseDto>> CancelAdjustment(
        int id,
        [FromQuery] int employeeId)
    {
        try
        {
            var adjustment = await _adjustmentService.CancelAdjustmentRequestAsync(id, employeeId);
            return Ok(AdjustmentResponseDto.FromModel(adjustment));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Get audit trail for an adjustment
    /// </summary>
    [HttpGet("{id}/audit-trail")]
    [ProducesResponseType(typeof(List<Models.AdjustmentAuditLog>), StatusCodes.Status200OK)]
    public async Task<ActionResult> GetAdjustmentAuditTrail(int id)
    {
        var auditLogs = await _adjustmentService.GetAdjustmentAuditTrailAsync(id);
        return Ok(auditLogs);
    }

    /// <summary>
    /// Detect and report missing punches
    /// </summary>
    [HttpGet("detect-missing-punches")]
    [ProducesResponseType(typeof(List<AttendanceRecordResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult> DetectMissingPunches(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        var records = await _adjustmentService.DetectMissingPunchesAsync(startDate, endDate);
        var response = records.Select(AttendanceRecordResponseDto.FromModel).ToList();
        return Ok(response);
    }

    /// <summary>
    /// Get adjustment statistics for reporting
    /// </summary>
    [HttpGet("statistics")]
    [ProducesResponseType(typeof(AdjustmentStatistics), StatusCodes.Status200OK)]
    public async Task<ActionResult<AdjustmentStatistics>> GetAdjustmentStatistics(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] int? departmentId = null)
    {
        var statistics = await _adjustmentService.GetAdjustmentStatisticsAsync(
            startDate,
            endDate,
            departmentId);

        return Ok(statistics);
    }
}
