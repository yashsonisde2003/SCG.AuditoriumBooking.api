namespace SCG.AuditoriumBooking.api.Application.Features.Auditoriums.DTOs;

public class AuditoriumResponse
{
    public int AuditoriumId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public int? Capacity { get; set; }
    public string? Description { get; set; }
    public string? ImagePath1 { get; set; }
    public string? ImagePath2 { get; set; }
    public bool IsActive { get; set; }
}