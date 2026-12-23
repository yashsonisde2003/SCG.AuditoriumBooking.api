
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCG.AuditoriumBooking.api.Application.Features.Bookings.DTOs;
using SCG.AuditoriumBooking.api.Application.Features.Bookings.Services;

namespace SCG.AuditoriumBooking.api.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    // Submit a booking request
    [HttpPost]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> CreateBooking(
        [FromBody] CreateBookingRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (userId == null)
            return Unauthorized();

        var result = await _bookingService.CreateBookingAsync(
            userId.Value,
            request,
            cancellationToken);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    // Approve or reject a booking request
    [HttpPatch("{bookingId:int}/review")]
    [Authorize(Roles = "AuditoriumAdmin")]
    public async Task<IActionResult> ReviewBooking(
        int bookingId,
        [FromBody] ReviewBookingRequestDto request,
        CancellationToken cancellationToken)
    {
        var adminId = GetCurrentUserId();

        if (adminId == null)
            return Unauthorized();

        var result = await _bookingService.ReviewBookingAsync(
            adminId.Value,
            bookingId,
            request,    
            cancellationToken);

        return Ok(result);
    }

    // Retrieve bookings assigned to the logged-in Auditorium Admin
    [HttpGet("managed-bookings")]
    [Authorize(Roles = "AuditoriumAdmin")]
    public async Task<IActionResult> GetManagedBookings(
        CancellationToken cancellationToken)
    {
        var adminId = GetCurrentUserId();

        if (adminId == null)
            return Unauthorized();

        var result =
            await _bookingService.GetBookingsForAuditoriumAdminAsync(
                adminId.Value,
                cancellationToken);

        return Ok(result);
    }

    // ============================================================
    // GET ALL BOOKINGS
    // GET: api/bookings/all
    // SUPER ADMIN
    // ============================================================

    [HttpGet("all")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> GetAllBookings(
        [FromQuery] AllBookingsQueryDto query,
        CancellationToken cancellationToken)
    {
        var result = await _bookingService.GetAllBookingsAsync(
            query,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("my-bookings")]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> GetMyBookings(
        CancellationToken cancellationToken)
    {
        // Get the authenticated user's ID from JWT claims.
        var userIdClaim = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        var result = await _bookingService.GetMyBookingsAsync(
            userId,
            cancellationToken);

        return Ok(result);
    }

    private int? GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? User.FindFirstValue("sub");

        return int.TryParse(userId, out var id) ? id : null;
    }
}
