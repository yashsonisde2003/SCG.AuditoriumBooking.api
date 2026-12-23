using System.ComponentModel.DataAnnotations;

namespace SCG.AuditoriumBooking.api.Application.Features.Bookings.DTOs;

public class CreateBookingRequestDto
{
    [Required]
    public int AuditoriumId { get; set; }

    [Required]
    public DateOnly BookingDate { get; set; }

    [Required]
    [StringLength(200)]
    public string EventName { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int? Attendees { get; set; }
}