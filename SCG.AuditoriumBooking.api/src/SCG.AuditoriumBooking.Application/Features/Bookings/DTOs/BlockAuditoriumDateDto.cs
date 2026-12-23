using System.ComponentModel.DataAnnotations;

namespace SCG.AuditoriumBooking.api.Application.Features.Bookings.DTOs;

public class BlockAuditoriumDateDto
{
    [Required]
    public DateOnly AvailabilityDate { get; set; }

    [StringLength(500)]
    public string? Remarks { get; set; }
}