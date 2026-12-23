namespace SCG.AuditoriumBooking.api.Application.Features.Bookings.DTOs;

public class BookingResponseDto
{
    public int BookingId { get; set; }

    public int AuditoriumId { get; set; }

    public string AuditoriumName { get; set; } = string.Empty;

    public int UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public DateOnly BookingDate { get; set; }

    public TimeSpan StartTime { get; set; }

    public TimeSpan EndTime { get; set; }

    public string EventName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int? Attendees { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? ApprovedAt { get; set; }

    public string? ApproverName { get; set; }

    public string? RejectionReason { get; set; }
}