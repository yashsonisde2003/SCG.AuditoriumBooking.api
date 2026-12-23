using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SCG.AuditoriumBooking.api.Application.Features.AuditoriumRequests.DTOs;
using SCG.AuditoriumBooking.api.Logging;
using SCG.AuditoriumBooking.Application.Features.Authentication.AuditoriumAdminRequest.Services;

namespace SCG.AuditoriumBooking.api.Controllers;

[ApiController]
[Route("api/auditorium-requests")]
[Authorize(Roles = "SuperAdmin")]
public class AuditoriumRequestController : ControllerBase
{
    private readonly ManageAuditoriumRequestsService _service;
    private readonly AuditLogger _auditLogger;

    public AuditoriumRequestController(
        ManageAuditoriumRequestsService service,
        AuditLogger auditLogger)
    {
        _service = service;
        _auditLogger = auditLogger;
    }

    [HttpGet]
    public async Task<IActionResult> GetRequests(
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var validStatuses = new[] { "Pending", "Approved", "Rejected" };

        if (!string.IsNullOrWhiteSpace(status) &&
            !validStatuses.Contains(status, StringComparer.OrdinalIgnoreCase))
        {
            return BadRequest(new { message = "Invalid request status." });
        }

        var requests = await _service.GetRequestsAsync(
            status,
            cancellationToken);

        return Ok(requests);
    }

    [HttpPost("{requestId:int}/approve")]
    public async Task<IActionResult> Approve(
        int requestId,
        CancellationToken cancellationToken)
    {
        if (!TryGetReviewerUserId(out var reviewerUserId))
            return Unauthorized(new { message = "User ID claim is missing." });

        try
        {
            await _service.ApproveAsync(
                requestId,
                reviewerUserId,
                cancellationToken);

            _auditLogger.Log(
                userId: reviewerUserId,
                action: "AuditoriumRequestApproval",
                status: "Success",
                description: $"Auditorium request {requestId} approved.");

            return Ok(new
            {
                message = "Request approved. Auditorium Admin account and auditorium have been created."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sqlException &&
                  (sqlException.Number == 2601 ||
                   sqlException.Number == 2627))
        {
            return Conflict(new
            {
                message = "An account with this email address already exists."
            });
        }
        catch (Exception)
        {
            _auditLogger.Log(
                userId: reviewerUserId,
                action: "AuditoriumRequestApproval",
                status: "Failure",
                description: $"Approval of auditorium request {requestId} failed.");

            throw;
        }
    }

    [HttpPost("{requestId:int}/reject")]
    public async Task<IActionResult> Reject(
        int requestId,
        [FromBody] ReviewAuditoriumRequestDto request,
        CancellationToken cancellationToken)
    {
        if (!TryGetReviewerUserId(out var reviewerUserId))
            return Unauthorized(new { message = "User ID claim is missing." });

        try
        {
            await _service.RejectAsync(
                requestId,
                reviewerUserId,
                request.Remarks,
                cancellationToken);

            _auditLogger.Log(
                userId: reviewerUserId,
                action: "AuditoriumRequestRejection",
                status: "Success",
                description: $"Auditorium request {requestId} rejected.");

            return Ok(new
            {
                message = "Auditorium registration request rejected."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (Exception)
        {
            _auditLogger.Log(
                userId: reviewerUserId,
                action: "AuditoriumRequestRejection",
                status: "Failure",
                description: $"Rejection of auditorium request {requestId} failed.");

            throw;
        }
    }

    private bool TryGetReviewerUserId(out int userId)
    {
        var claimValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? User.FindFirstValue("UserId");

        return int.TryParse(claimValue, out userId);
    }
}