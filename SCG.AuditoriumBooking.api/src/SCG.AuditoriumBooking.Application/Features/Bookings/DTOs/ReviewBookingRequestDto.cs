using System.ComponentModel.DataAnnotations;

namespace SCG.AuditoriumBooking.api.Application.Features.Bookings.DTOs;

public class ReviewBookingRequestDto
{
    [Required]
    public bool IsApproved { get; set; }

    [StringLength(1000)]
    public string? RejectionReason { get; set; }
}