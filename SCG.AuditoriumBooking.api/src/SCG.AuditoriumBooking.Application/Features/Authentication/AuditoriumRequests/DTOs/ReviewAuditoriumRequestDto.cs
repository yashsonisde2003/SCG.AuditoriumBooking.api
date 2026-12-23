using System.ComponentModel.DataAnnotations;

namespace SCG.AuditoriumBooking.api.Application.Features.AuditoriumRequests.DTOs;

public sealed class ReviewAuditoriumRequestDto
{
    [StringLength(500)]
    public string? Remarks { get; set; }
}