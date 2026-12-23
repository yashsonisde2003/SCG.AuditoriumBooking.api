
using System.ComponentModel.DataAnnotations;

namespace SCG.AuditoriumBooking.api.Application.Features.Auditoriums.DTOs;

public class UpdateAuditoriumRequest
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Location { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than zero.")]
    public int? Capacity { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }
}
