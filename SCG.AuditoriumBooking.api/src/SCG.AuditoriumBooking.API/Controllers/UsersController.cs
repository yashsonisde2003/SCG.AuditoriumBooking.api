
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCG.AuditoriumBooking.Application.Features.UserManagement.Services;
using SCG.AuditoriumBooking.api.Application.Features.UserManagement.DTOs;
using SCG.AuditoriumBooking.api.Logging;

namespace SCG.AuditoriumBooking.api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "SuperAdmin")]
public class UsersController : ControllerBase
{
    private readonly UserManagementService _userManagementService;
    private readonly AuditLogger _auditLogger;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        UserManagementService userManagementService,
        AuditLogger auditLogger,
        ILogger<UsersController> logger)
    {
        _userManagementService = userManagementService;
        _auditLogger = auditLogger;
        _logger = logger;
    }

    // GET: api/users
    [HttpGet]
    public async Task<IActionResult> GetAllUsers(
        CancellationToken cancellationToken)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        try
        {
            var users = await _userManagementService.GetAllUsersAsync(
                role,
                cancellationToken);

            return Ok(new
            {
                message = "Users retrieved successfully.",
                data = users
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve users.");

            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "Unable to retrieve users." });
        }
    }

    // PATCH: api/users/{id}/status
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateUserStatus(
        int id,
        [FromBody] UpdateUserStatusRequest request,
        CancellationToken cancellationToken)
    {
        var currentUserIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        var currentUserRole =
            User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        if (!int.TryParse(currentUserIdValue, out var currentUserId))
        {
            return Unauthorized(new
            {
                message = "Invalid user identity."
            });
        }

        try
        {
            var updatedUser =
                await _userManagementService.UpdateUserStatusAsync(
                    id,
                    request.IsActive,
                    currentUserId,
                    currentUserRole,
                    cancellationToken);

            var message = request.IsActive
                ? "User account activated successfully."
                : "User account deactivated successfully.";

            _auditLogger.Log(
                userId: currentUserId,
                action: request.IsActive
                    ? "ActivateUser"
                    : "DeactivateUser",
                status: "Success",
                description:
                    $"HTTP {StatusCodes.Status200OK} - {message} TargetUserId: {id}");

            return Ok(new
            {
                message,
                data = updatedUser
            });
        }
        catch (KeyNotFoundException ex)
        {
            _auditLogger.Log(
                userId: currentUserId,
                action: "UpdateUserStatus",
                status: "Failure",
                description:
                    $"HTTP {StatusCodes.Status404NotFound} - {ex.Message} TargetUserId: {id}");

            return NotFound(new
            {
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            _auditLogger.Log(
                userId: currentUserId,
                action: "UpdateUserStatus",
                status: "Failure",
                description:
                    $"HTTP {StatusCodes.Status403Forbidden} - {ex.Message} TargetUserId: {id}");

            return StatusCode(
                StatusCodes.Status403Forbidden,
                new { message = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            _auditLogger.Log(
                userId: currentUserId,
                action: "UpdateUserStatus",
                status: "Failure",
                description:
                    $"HTTP {StatusCodes.Status403Forbidden} - {ex.Message} TargetUserId: {id}");

            return Forbid();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to update status for user {UserId}.",
                id);

            _auditLogger.Log(
                userId: currentUserId,
                action: "UpdateUserStatus",
                status: "Failure",
                description:
                    $"HTTP {StatusCodes.Status500InternalServerError} - User status update failed. TargetUserId: {id}");

            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "Unable to update user status." });
        }
    }
}
