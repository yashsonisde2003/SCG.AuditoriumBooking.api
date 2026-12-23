
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;
using SCG.AuditoriumBooking.api.Application.Features.Auditoriums.DTOs;
//using SCG.AuditoriumBooking.api.Application.Features.AuditLogs;
using SCG.AuditoriumBooking.api.Domain.Entities;
//using SCG.AuditoriumBooking.api.Models.Requests;
using SCG.AuditoriumBooking.Application.Features.Auditoriums.Services;
using System.Security.Claims;

namespace SCG.AuditoriumBooking.api.Controllers;

[ApiController]
[Route("api/auditoriums")]
public class AuditoriumController : ControllerBase
{
    private readonly AuditoriumService _auditoriumService;
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly ILogger<AuditoriumController> _logger;

    public AuditoriumController(
        AuditoriumService auditoriumService,
        IAuditLogRepository auditLogRepository,
        ILogger<AuditoriumController> logger)
    {
        _auditoriumService = auditoriumService;
        _auditLogRepository = auditLogRepository;
        _logger = logger;
    }

    // ============================================================
    // PRIVATE AUDIT LOGGING METHOD
    // ============================================================

    private async Task LogAuditAsync(
        string action,
        string status,
        int statusCode,
        string responseMessage,
        int? userId,
        CancellationToken cancellationToken)
    {
        try
        {
            var auditLog = new AuditLog
            {
                UserId = userId,
                Action = action,
                Status = status,
                Description = $"HTTP {statusCode} - {responseMessage}",
                CreatedAt = DateTime.UtcNow
            };

            await _auditLogRepository.AddAsync(
                auditLog,
                cancellationToken);
        }
        catch (Exception ex)
        {
            // Audit logging failure must not affect the API operation.
            _logger.LogError(
                ex,
                "Failed to save audit log for action {Action}",
                action);
        }
    }

    // ============================================================
    // PUBLIC AUDITORIUM APIs
    // ============================================================

    // GET: api/auditoriums
    // Public: Get all active auditoriums

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetActiveAuditoriums(
        CancellationToken cancellationToken)
    {
        var auditoriums =
            await _auditoriumService.GetActiveAuditoriumsAsync(
                cancellationToken);

        return Ok(auditoriums);
    }

    // GET: api/auditoriums/{id}
    // Public: Get one active auditorium

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetActiveAuditoriumById(
        int id,
        CancellationToken cancellationToken)
    {
        var auditorium =
            await _auditoriumService.GetActiveAuditoriumByIdAsync(
                id,
                cancellationToken);

        if (auditorium is null)
        {
            return NotFound(new
            {
                Message = "Auditorium not found or is currently unavailable."
            });
        }

        return Ok(auditorium);
    }

    // ============================================================
    // AUDITORIUM MANAGEMENT APIs
    // ============================================================

    // GET: api/auditoriums/manage
    // SuperAdmin: Get all auditoriums
    // AuditoriumAdmin: Get only their own auditoriums

    [HttpGet("manage")]
    [Authorize(Roles = "SuperAdmin,AuditoriumAdmin")]
    public async Task<IActionResult> GetManagementAuditoriums(
        CancellationToken cancellationToken)
    {
        var userIdClaim =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out var userId))
        {
            const string message = "Invalid user identity.";

            await LogAuditAsync(
                "AuditoriumManagementView",
                "Failure",
                StatusCodes.Status401Unauthorized,
                message,
                null,
                cancellationToken);

            return Unauthorized(new { Message = message });
        }

        var role = User.FindFirstValue(ClaimTypes.Role);

        try
        {
            var auditoriums =
                await _auditoriumService.GetManagementAuditoriumsAsync(
                    role!,
                    userId,
                    cancellationToken);

            var message =
                "Auditorium management list retrieved successfully.";

            await LogAuditAsync(
                "AuditoriumManagementView",
                "Success",
                StatusCodes.Status200OK,
                message,
                userId,
                cancellationToken);

            return Ok(auditoriums);
        }
        catch (Exception)
        {
            const string message =
                "An unexpected error occurred while retrieving the auditorium management list.";

            await LogAuditAsync(
                "AuditoriumManagementView",
                "Failure",
                StatusCodes.Status500InternalServerError,
                message,
                userId,
                cancellationToken);

            throw;
        }
    }

    // GET: api/auditoriums/manage/{id}
    // SuperAdmin: Get any auditorium
    // AuditoriumAdmin: Get only their own auditorium

    [HttpGet("manage/{id:int}")]
    [Authorize(Roles = "SuperAdmin,AuditoriumAdmin")]
    public async Task<IActionResult> GetManagementAuditoriumById(
        int id,
        CancellationToken cancellationToken)
    {
        var userIdClaim =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out var userId))
        {
            const string message = "Invalid user identity.";

            await LogAuditAsync(
                "AuditoriumManagementDetailsView",
                "Failure",
                StatusCodes.Status401Unauthorized,
                message,
                null,
                cancellationToken);

            return Unauthorized(new { Message = message });
        }

        var role = User.FindFirstValue(ClaimTypes.Role);

        try
        {
            var auditorium =
                await _auditoriumService.GetManagementAuditoriumByIdAsync(
                    id,
                    role!,
                    userId,
                    cancellationToken);

            if (auditorium is null)
            {
                const string message = "Auditorium not found.";

                await LogAuditAsync(
                    "AuditoriumManagementDetailsView",
                    "Failure",
                    StatusCodes.Status404NotFound,
                    message,
                    userId,
                    cancellationToken);

                return NotFound(new { Message = message });
            }

            const string successMessage =
                "Auditorium management details retrieved successfully.";

            await LogAuditAsync(
                "AuditoriumManagementDetailsView",
                "Success",
                StatusCodes.Status200OK,
                successMessage,
                userId,
                cancellationToken);

            return Ok(auditorium);
        }
        catch (UnauthorizedAccessException)
        {
            const string message =
                "You are not authorized to access this auditorium.";

            await LogAuditAsync(
                "AuditoriumManagementDetailsView",
                "Failure",
                StatusCodes.Status403Forbidden,
                message,
                userId,
                cancellationToken);

            return StatusCode(
                StatusCodes.Status403Forbidden,
                new { Message = message });
        }
        catch (Exception)
        {
            const string message =
                "An unexpected error occurred while retrieving auditorium details.";

            await LogAuditAsync(
                "AuditoriumManagementDetailsView",
                "Failure",
                StatusCodes.Status500InternalServerError,
                message,
                userId,
                cancellationToken);

            throw;
        }
    }

    // ============================================================
    // UPDATE AUDITORIUM DETAILS
    // ============================================================

    // PUT: api/auditoriums/{id}
    // AuditoriumAdmin: Update their own auditorium

    [HttpPut("{id:int}")]
    [Authorize(Roles = "AuditoriumAdmin")]
    public async Task<IActionResult> UpdateAuditorium(
        int id,
        [FromBody] UpdateAuditoriumRequest request,
        CancellationToken cancellationToken)
    {
        var userIdClaim =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out var userId))
        {
            const string message = "Invalid user identity.";

            await LogAuditAsync(
                "AuditoriumUpdate",
                "Failure",
                StatusCodes.Status401Unauthorized,
                message,
                null,
                cancellationToken);

            return Unauthorized(new { Message = message });
        }

        try
        {
            var auditorium =
                await _auditoriumService.UpdateAuditoriumAsync(
                    id,
                    userId,
                    request,
                    cancellationToken);

            if (auditorium is null)
            {
                const string message = "Auditorium not found.";

                await LogAuditAsync(
                    "AuditoriumUpdate",
                    "Failure",
                    StatusCodes.Status404NotFound,
                    message,
                    userId,
                    cancellationToken);

                return NotFound(new { Message = message });
            }

            const string successMessage =
                "Auditorium details updated successfully.";

            await LogAuditAsync(
                "AuditoriumUpdate",
                "Success",
                StatusCodes.Status200OK,
                successMessage,
                userId,
                cancellationToken);

            return Ok(new
            {
                Message = successMessage,
                Data = auditorium
            });
        }
        catch (UnauthorizedAccessException)
        {
            const string message =
                "You are not authorized to update this auditorium.";

            await LogAuditAsync(
                "AuditoriumUpdate",
                "Failure",
                StatusCodes.Status403Forbidden,
                message,
                userId,
                cancellationToken);

            return StatusCode(
                StatusCodes.Status403Forbidden,
                new { Message = message });
        }
        catch (Exception)
        {
            const string message =
                "An unexpected error occurred while updating auditorium details.";

            await LogAuditAsync(
                "AuditoriumUpdate",
                "Failure",
                StatusCodes.Status500InternalServerError,
                message,
                userId,
                cancellationToken);

            throw;
        }
    }

    // ============================================================
    // UPLOAD / REPLACE AUDITORIUM IMAGES
    // ============================================================

    // PUT: api/auditoriums/{id}/images
    // AuditoriumAdmin: Upload or replace auditorium images

    [HttpPut("{id:int}/images")]
    [Authorize(Roles = "AuditoriumAdmin")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadAuditoriumImages(
        int id,
        [FromForm] UploadAuditoriumImagesRequest request,
        CancellationToken cancellationToken)
    {
        var userIdClaim =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out var userId))
        {
            const string message = "Invalid user identity.";

            await LogAuditAsync(
                "AuditoriumImageUpload",
                "Failure",
                StatusCodes.Status401Unauthorized,
                message,
                null,
                cancellationToken);

            return Unauthorized(new { Message = message });
        }

        try
        {
            await using var stream1 =
                request.Image1?.OpenReadStream();

            await using var stream2 =
                request.Image2?.OpenReadStream();

            var auditorium =
                await _auditoriumService.UploadAuditoriumImagesAsync(
                    id,
                    userId,
                    stream1,
                    request.Image1?.FileName,
                    request.Image1?.Length ?? 0,
                    stream2,
                    request.Image2?.FileName,
                    request.Image2?.Length ?? 0,
                    cancellationToken);

            if (auditorium is null)
            {
                const string message = "Auditorium not found.";

                await LogAuditAsync(
                    "AuditoriumImageUpload",
                    "Failure",
                    StatusCodes.Status404NotFound,
                    message,
                    userId,
                    cancellationToken);

                return NotFound(new { Message = message });
            }

            var uploadedImages = new List<string>();

            if (request.Image1 is not null)
                uploadedImages.Add("Image 1");

            if (request.Image2 is not null)
                uploadedImages.Add("Image 2");

            var successMessage =
                $"Auditorium images uploaded successfully. Replaced: {string.Join(", ", uploadedImages)}.";

            await LogAuditAsync(
                "AuditoriumImageUpload",
                "Success",
                StatusCodes.Status200OK,
                successMessage,
                userId,
                cancellationToken);

            return Ok(new
            {
                Message = "Auditorium images uploaded successfully.",
                Data = auditorium
            });
        }
        catch (ArgumentException ex)
        {
            await LogAuditAsync(
                "AuditoriumImageUpload",
                "Failure",
                StatusCodes.Status400BadRequest,
                ex.Message,
                userId,
                cancellationToken);

            return BadRequest(new { Message = ex.Message });
        }
        catch (UnauthorizedAccessException)
        {
            const string message =
                "You are not authorized to update these auditorium images.";

            await LogAuditAsync(
                "AuditoriumImageUpload",
                "Failure",
                StatusCodes.Status403Forbidden,
                message,
                userId,
                cancellationToken);

            return StatusCode(
                StatusCodes.Status403Forbidden,
                new { Message = message });
        }
        catch (Exception)
        {
            const string message =
                "An unexpected error occurred while uploading auditorium images.";

            await LogAuditAsync(
                "AuditoriumImageUpload",
                "Failure",
                StatusCodes.Status500InternalServerError,
                message,
                userId,
                cancellationToken);

            throw;
        }
    }

    // ============================================================
    // ACTIVATE / DEACTIVATE AUDITORIUM
    // ============================================================

    // PATCH: api/auditoriums/{id}/status
    // SuperAdmin: Activate or deactivate an auditorium

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> UpdateAuditoriumStatus(
        int id,
        [FromBody] UpdateAuditoriumStatusRequest request,
        CancellationToken cancellationToken)
    {
        var userIdClaim =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out var userId))
        {
            const string message = "Invalid user identity.";

            await LogAuditAsync(
                "AuditoriumStatusUpdate",
                "Failure",
                StatusCodes.Status401Unauthorized,
                message,
                null,
                cancellationToken);

            return Unauthorized(new { Message = message });
        }

        try
        {
            var auditorium =
                await _auditoriumService.UpdateAuditoriumStatusAsync(
                    id,
                    userId,
                    request,
                    cancellationToken);

            if (auditorium is null)
            {
                const string message = "Auditorium not found.";

                await LogAuditAsync(
                    "AuditoriumStatusUpdate",
                    "Failure",
                    StatusCodes.Status404NotFound,
                    message,
                    userId,
                    cancellationToken);

                return NotFound(new { Message = message });
            }

            var successMessage = request.IsActive
                ? "Auditorium activated successfully."
                : "Auditorium deactivated successfully.";

            await LogAuditAsync(
                "AuditoriumStatusUpdate",
                "Success",
                StatusCodes.Status200OK,
                successMessage,
                userId,
                cancellationToken);

            return Ok(new
            {
                Message = successMessage,
                Data = auditorium
            });
        }
        catch (Exception)
        {
            const string message =
                "An unexpected error occurred while updating auditorium status.";

            await LogAuditAsync(
                "AuditoriumStatusUpdate",
                "Failure",
                StatusCodes.Status500InternalServerError,
                message,
                userId,
                cancellationToken);

            throw;
        }
    }
}
