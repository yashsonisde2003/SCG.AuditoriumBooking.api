using SCG.AuditoriumBooking.api.Application.Features.Bookings.DTOs;
using SCG.AuditoriumBooking.api.Domain.Entities;

namespace SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;

public interface IBookingRepository
{
    Task<T> ExecuteSerializableAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default);

    Task<bool> LockAuditoriumAsync(
        int auditoriumId,
        CancellationToken cancellationToken = default);

    Task<Auditorium?> GetAuditoriumAsync(
        int auditoriumId,
        CancellationToken cancellationToken = default);

    Task<User?> GetUserAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task<int?> GetBookingAuditoriumIdAsync(
        int bookingId,
        CancellationToken cancellationToken = default);

    Task<Booking?> GetByIdAsync(
        int bookingId,
        CancellationToken cancellationToken = default);

    Task<Booking?> GetApprovedBookingAsync(
        int auditoriumId,
        DateOnly bookingDate,
        CancellationToken cancellationToken = default);

    Task<bool> IsDateUnavailableAsync(
        int auditoriumId,
        DateOnly bookingDate,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Booking booking,
        CancellationToken cancellationToken = default);

    Task<List<Booking>> GetBookingsForDateRangeAsync(
    int auditoriumId,
    DateOnly startDate,
    DateOnly endDate,
    CancellationToken cancellationToken = default);

    Task<List<DateOnly>> GetUnavailableDatesAsync(
        int auditoriumId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default);

    Task<AuditoriumAvailability?> GetUnavailableDateRecordAsync(
        int auditoriumId,
        DateOnly availabilityDate,
        CancellationToken cancellationToken = default);

    Task<List<AuditoriumAvailability>> GetUnavailableDateRecordsAsync(
    int auditoriumId,
    DateOnly startDate,
    DateOnly endDate,
    CancellationToken cancellationToken = default);

    Task AddAvailabilityAsync(
        AuditoriumAvailability availability,
        CancellationToken cancellationToken = default);

    Task RemoveAvailabilityAsync(
        AuditoriumAvailability availability,
        CancellationToken cancellationToken = default);

    Task<List<Booking>> GetBookingsByUserIdAsync(
    int userId,
    CancellationToken cancellationToken = default);

    Task<List<Booking>> GetBookingsByAuditoriumAdminIdAsync(
    int adminId,
    CancellationToken cancellationToken = default);

    Task<(List<Booking> Items, int TotalCount)> GetAllBookingsAsync(
    AllBookingsQueryDto query,
    CancellationToken cancellationToken = default);
}