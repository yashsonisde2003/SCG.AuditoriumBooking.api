using SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;
using SCG.AuditoriumBooking.api.Application.Features.Bookings.DTOs;
using SCG.AuditoriumBooking.api.Domain.Entities;

namespace SCG.AuditoriumBooking.api.Application.Features.Bookings.Services;

public class AuditoriumAvailabilityService : IAuditoriumAvailabilityService
{
    private const string AuditoriumAdminRole = "AuditoriumAdmin";
    private const string SuperAdminRole = "SuperAdmin";

    private const string UserRole = "User";

    private readonly IBookingRepository _bookingRepository;

    public AuditoriumAvailabilityService(
        IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    public async Task BlockDateAsync(
        int adminId,
        int auditoriumId,
        BlockAuditoriumDateDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (auditoriumId <= 0)
            throw new ArgumentException("Invalid auditorium ID.");

        if (request.AvailabilityDate <
            DateOnly.FromDateTime(DateTime.Today))
        {
            throw new InvalidOperationException(
                "Past dates cannot be marked unavailable.");
        }

        if (request.Remarks?.Length > 500)
            throw new ArgumentException(
                "Remarks cannot exceed 500 characters.");

        await _bookingRepository.ExecuteSerializableAsync(
            async ct =>
            {
                // Acquire the auditorium lock first.
                var locked = await _bookingRepository.LockAuditoriumAsync(
                    auditoriumId, ct);

                if (!locked)
                    throw new KeyNotFoundException("Auditorium not found.");

                var auditorium =
                    await _bookingRepository.GetAuditoriumAsync(
                        auditoriumId, ct);

                if (auditorium is null)
                    throw new KeyNotFoundException("Auditorium not found.");

                // Validate the active Auditorium Admin.
                var admin = await _bookingRepository.GetUserAsync(
                    adminId, ct);

                if (admin is null ||
                    !admin.IsActive ||
                    admin.RoleName != AuditoriumAdminRole)
                {
                    throw new UnauthorizedAccessException(
                        "Only an active Auditorium Admin can manage availability.");
                }

                // Ensure the admin owns this auditorium.
                if (auditorium.AdminId != adminId)
                    throw new UnauthorizedAccessException(
                        "You cannot manage availability for this auditorium.");

                // Prevent duplicate blocked dates.
                var existingRecord =
                    await _bookingRepository.GetUnavailableDateRecordAsync(
                        auditoriumId,
                        request.AvailabilityDate,
                        ct);

                if (existingRecord is not null)
                    throw new InvalidOperationException(
                        "This date is already marked unavailable.");

                // An approved booking cannot be blocked.
                var approvedBooking =
                    await _bookingRepository.GetApprovedBookingAsync(
                        auditoriumId,
                        request.AvailabilityDate,
                        ct);

                if (approvedBooking is not null)
                    throw new InvalidOperationException(
                        "A date with an approved booking cannot be blocked.");

                var availability = new AuditoriumAvailability
                {
                    AuditoriumId = auditoriumId,
                    AvailabilityDate = request.AvailabilityDate,
                    Remarks = string.IsNullOrWhiteSpace(request.Remarks)
                        ? null
                        : request.Remarks.Trim(),
                    ModifiedAt = DateTime.UtcNow,
                    ModifiedBy = adminId
                };

                await _bookingRepository.AddAvailabilityAsync(
                    availability, ct);

                return true;
            },
            cancellationToken);
    }

    public async Task UnblockDateAsync(
        int adminId,
        int auditoriumId,
        DateOnly availabilityDate,
        CancellationToken cancellationToken = default)
    {
        if (auditoriumId <= 0)
            throw new ArgumentException("Invalid auditorium ID.");

        await _bookingRepository.ExecuteSerializableAsync(
            async ct =>
            {
                // Acquire the same auditorium lock used by booking operations.
                var locked = await _bookingRepository.LockAuditoriumAsync(
                    auditoriumId, ct);

                if (!locked)
                    throw new KeyNotFoundException("Auditorium not found.");

                var auditorium =
                    await _bookingRepository.GetAuditoriumAsync(
                        auditoriumId, ct);

                if (auditorium is null)
                    throw new KeyNotFoundException("Auditorium not found.");

                var admin = await _bookingRepository.GetUserAsync(
                    adminId, ct);

                if (admin is null ||
                    !admin.IsActive ||
                    admin.RoleName != AuditoriumAdminRole)
                {
                    throw new UnauthorizedAccessException(
                        "Only an active Auditorium Admin can manage availability.");
                }

                if (auditorium.AdminId != adminId)
                    throw new UnauthorizedAccessException(
                        "You cannot manage availability for this auditorium.");

                var availability =
                    await _bookingRepository.GetUnavailableDateRecordAsync(
                        auditoriumId, availabilityDate, ct);

                if (availability is null)
                    throw new KeyNotFoundException(
                        "This date is not marked unavailable.");

                await _bookingRepository.RemoveAvailabilityAsync(
                    availability, ct);

                return true;
            },
            cancellationToken);
    }

    public async Task<List<BookingCalendarDayDto>> GetCalendarAsync(
        int requesterId,
        int auditoriumId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        if (auditoriumId <= 0)
            throw new ArgumentException("Invalid auditorium ID.");

        if (endDate < startDate)
            throw new ArgumentException(
                "End date cannot be earlier than start date.");

        if (endDate.DayNumber - startDate.DayNumber > 366)
            throw new ArgumentException(
                "Calendar range cannot exceed 367 days.");

        var requester = await _bookingRepository.GetUserAsync(
            requesterId, cancellationToken);

        if (requester is null || !requester.IsActive)
            throw new UnauthorizedAccessException(
                "Your account is inactive or does not exist.");

        var auditorium = await _bookingRepository.GetAuditoriumAsync(
            auditoriumId, cancellationToken);

        if (auditorium is null)
            throw new KeyNotFoundException("Auditorium not found.");

        // SuperAdmin can view all calendars.
        // AuditoriumAdmin can view only their assigned auditorium.
        // Users can view calendars of active auditoriums to request bookings.
        var canView =
            requester.RoleName == SuperAdminRole ||
            (requester.RoleName == AuditoriumAdminRole &&
             auditorium.AdminId == requesterId) ||
            (requester.RoleName == UserRole &&
             auditorium.IsActive);

        if (!canView)
            throw new UnauthorizedAccessException(
                "You cannot view this auditorium's calendar.");

        var bookings =
            await _bookingRepository.GetBookingsForDateRangeAsync(
                auditoriumId,
                startDate,
                endDate,
                cancellationToken);

        var unavailableRecords =
     await _bookingRepository.GetUnavailableDateRecordsAsync(
         auditoriumId,
         startDate,
         endDate,
         cancellationToken);

        var unavailableByDate = unavailableRecords
            .ToDictionary(
                a => a.AvailabilityDate,
                a => a.Remarks);

        var bookingsByDate = bookings
            .GroupBy(b => DateOnly.FromDateTime(b.BookingDate))
            .ToDictionary(group => group.Key, group => group.ToList());

        var today = DateOnly.FromDateTime(DateTime.Today);

        var calendar = new List<BookingCalendarDayDto>();

        for (var date = startDate;
             date <= endDate;
             date = date.AddDays(1))
        {
            bookingsByDate.TryGetValue(date, out var dateBookings);

            var approvedBooking = dateBookings?
                .FirstOrDefault(b => b.Status == "Approved");

            var pendingBooking = dateBookings?
                .FirstOrDefault(b => b.Status == "Pending");

            var day = new BookingCalendarDayDto
            {
                Date = date
            };

            if (approvedBooking is not null)
            {
                day.Status = "Booked";
                day.BookingId = approvedBooking.BookingId;
                day.EventName = approvedBooking.EventName;
            }
            else if (unavailableByDate.TryGetValue(date, out var remarks))
            {
                day.Status = "Unavailable";
                day.Remarks = remarks;
            }
            else if (date < today)
            {
                day.Status = "Past";
            }
            else if (pendingBooking is not null)
            {
                day.Status = "Pending";
                day.BookingId = pendingBooking.BookingId;
                day.EventName = pendingBooking.EventName;
            }
            else
            {
                day.Status = "Available";
            }

            calendar.Add(day);
        }

        return calendar;
    }
}