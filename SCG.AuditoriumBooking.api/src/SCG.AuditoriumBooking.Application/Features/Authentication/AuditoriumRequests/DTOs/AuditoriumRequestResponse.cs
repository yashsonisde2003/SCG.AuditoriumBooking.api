namespace SCG.AuditoriumBooking.api.Application.Features.AuditoriumRequests.DTOs;

public sealed class AuditoriumRequestResponse
{
    public int RequestId { get; set; }

    public string AdminName { get; set; } = "";

    public string Email { get; set; } = "";

    public string ContactNumber { get; set; } = "";

    public string AuditoriumName { get; set; } = "";

    public string? Location { get; set; }

    public int? Capacity { get; set; }

    public string? Description { get; set; }

    public string Status { get; set; } = "";

    public DateTime RequestedAt { get; set; }

    public string? Remarks { get; set; }
}