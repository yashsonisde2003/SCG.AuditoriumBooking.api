using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCG.AuditoriumBooking.api.Application.Features.Bookings.DTOs;
using SCG.AuditoriumBooking.api.Application.Features.Bookings.Services;

namespace SCG.AuditoriumBooking.api.Controllers;

[ApiController]
[Route("api/auditorium-availability")]
[Authorize]
public class AuditoriumAvailabilityController : ControllerBase
{
    private readonly IAuditoriumAvailabilityService _availabilityService;

    public AuditoriumAvailabilityController(
        IAuditoriumAvailabilityService availabilityService)
    {
        _availabilityService = availabilityService;
    }

    // ============================================================
    // GET AUDITORIUM CALENDAR
    // User, SuperAdmin, AuditoriumAdmin
    // GET: api/auditorium-availability/{auditoriumId}/calendar
    // ============================================================

    [HttpGet("{auditoriumId:int}/calendar")]
    [Authorize(Roles = "User,SuperAdmin,AuditoriumAdmin")]
    public async Task<IActionResult> GetCalendar(
        int auditoriumId,
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate,
        CancellationToken cancellationToken)
    {
        var requesterId = GetCurrentUserId();

        if (requesterId == null)
            return Unauthorized();

        if (endDate < startDate)
            return BadRequest("End date cannot be earlier than start date.");

        try
        {
            var result = await _availabilityService.GetCalendarAsync(
                requesterId.Value,
                auditoriumId,
                startDate,
                endDate,
                cancellationToken);

            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }


    // ============================================================
    // BLOCK AUDITORIUM DATE
    // AuditoriumAdmin only
    // POST: api/auditorium-availability/{auditoriumId}/block
    // ============================================================

    [HttpPost("{auditoriumId:int}/block")]
    [Authorize(Roles = "AuditoriumAdmin")]
    public async Task<IActionResult> BlockDate(
        int auditoriumId,
        [FromBody] BlockAuditoriumDateDto request,
        CancellationToken cancellationToken)
    {
        var adminId = GetCurrentUserId();

        if (adminId == null)
            return Unauthorized();

        try
        {
            await _availabilityService.BlockDateAsync(
                adminId.Value,
                auditoriumId,
                request,
                cancellationToken);

            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }


    // ============================================================
    // UNBLOCK AUDITORIUM DATE
    // AuditoriumAdmin only
    // DELETE: api/auditorium-availability/{auditoriumId}/unblock/{date}
    // ============================================================

    [HttpDelete("{auditoriumId:int}/unblock/{date}")]
    [Authorize(Roles = "AuditoriumAdmin")]
    public async Task<IActionResult> UnblockDate(
        int auditoriumId,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        var adminId = GetCurrentUserId();

        if (adminId == null)
            return Unauthorized();

        try
        {
            await _availabilityService.UnblockDateAsync(
                adminId.Value,
                auditoriumId,
                date,
                cancellationToken);

            return NoContent();
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }


    // ============================================================
    // GET CURRENT USER ID
    // ============================================================

    private int? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? User.FindFirstValue("sub");

        return int.TryParse(userId, out var id) ? id : null;
    }
}