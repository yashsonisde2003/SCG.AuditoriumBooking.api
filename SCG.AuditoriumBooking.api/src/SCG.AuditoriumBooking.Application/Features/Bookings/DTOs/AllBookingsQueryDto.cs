
namespace SCG.AuditoriumBooking.api.Application.Features.Bookings.DTOs;

public class AllBookingsQueryDto
{
    public string? Search { get; set; }

    public int? AuditoriumId { get; set; }

    public string? Status { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public string SortBy { get; set; } = "BookingDate";

    public string SortOrder { get; set; } = "Descending";

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}
