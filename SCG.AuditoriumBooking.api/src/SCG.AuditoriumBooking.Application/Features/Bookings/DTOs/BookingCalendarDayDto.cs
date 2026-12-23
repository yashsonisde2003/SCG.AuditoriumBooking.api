namespace SCG.AuditoriumBooking.api.Application.Features.Bookings.DTOs;

public class BookingCalendarDayDto
{
    public DateOnly Date { get; set; }

    public string Status { get; set; } = string.Empty;

    public int? BookingId { get; set; }

    public string? EventName { get; set; }

    public string? Remarks { get; set; }
}