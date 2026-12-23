using SCG.AuditoriumBooking.api.Application.Features.Bookings.DTOs;

namespace SCG.AuditoriumBooking.api.Application.Features.Bookings.Services;

public interface IAuditoriumAvailabilityService
{
    Task BlockDateAsync(
        int adminId,
        int auditoriumId,
        BlockAuditoriumDateDto request,
        CancellationToken cancellationToken = default);

    Task UnblockDateAsync(
        int adminId,
        int auditoriumId,
        DateOnly availabilityDate,
        CancellationToken cancellationToken = default);

    Task<List<BookingCalendarDayDto>> GetCalendarAsync(
        int requesterId,
        int auditoriumId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default);
}