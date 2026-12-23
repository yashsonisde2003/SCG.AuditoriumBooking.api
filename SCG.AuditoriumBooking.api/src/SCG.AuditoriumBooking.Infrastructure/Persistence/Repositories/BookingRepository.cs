using Microsoft.EntityFrameworkCore;
using SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;
using SCG.AuditoriumBooking.api.Application.Features.Bookings.DTOs;
using SCG.AuditoriumBooking.api.Domain.Entities;
using SCG.AuditoriumBooking.api.Infrastructure.Persistence;
using System.Data;

namespace SCG.AuditoriumBooking.api.Infrastructure.Persistence.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly AppDbContext _context;

    public BookingRepository(AppDbContext context)
    {
        _context = context;
    }


    public async Task<(List<Booking> Items, int TotalCount)> GetAllBookingsAsync(
        AllBookingsQueryDto query,
        CancellationToken cancellationToken = default)
    {
        var bookings = _context.Bookings
            .AsNoTracking()
            .AsQueryable();

        // SEARCH
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();

            bookings = bookings.Where(b =>
                b.EventName.Contains(search) ||
                b.User.Name.Contains(search) ||
                b.Auditorium.Name.Contains(search) ||
                b.BookingId.ToString().Contains(search));
        }

        // AUDITORIUM FILTER
        if (query.AuditoriumId.HasValue)
        {
            bookings = bookings.Where(b =>
                b.AuditoriumId == query.AuditoriumId.Value);
        }

        // STATUS FILTER
        if (!string.IsNullOrWhiteSpace(query.Status) &&
            !query.Status.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            bookings = bookings.Where(b =>
                b.Status == query.Status);
        }

        // DATE FILTER
        if (query.FromDate.HasValue)
        {
            var fromDate = query.FromDate.Value.ToDateTime(TimeOnly.MinValue);

            bookings = bookings.Where(b =>
                b.BookingDate >= fromDate);
        }

        if (query.ToDate.HasValue)
        {
            var toDateExclusive = query.ToDate.Value
                .AddDays(1)
                .ToDateTime(TimeOnly.MinValue);

            bookings = bookings.Where(b =>
                b.BookingDate < toDateExclusive);
        }

        // TOTAL COUNT BEFORE PAGINATION
        var totalCount = await bookings.CountAsync(cancellationToken);

        // SORTING
        var descending = string.Equals(
            query.SortOrder,
            "Descending",
            StringComparison.OrdinalIgnoreCase);

        IOrderedQueryable<Booking> orderedBookings =
            (query.SortBy ?? "BookingDate").ToLowerInvariant() switch
            {
                "createdat" => descending
                    ? bookings.OrderByDescending(b => b.CreatedAt)
                    : bookings.OrderBy(b => b.CreatedAt),

                "status" => descending
                    ? bookings.OrderByDescending(b => b.Status)
                    : bookings.OrderBy(b => b.Status),

                "auditorium" => descending
                    ? bookings.OrderByDescending(b => b.Auditorium.Name)
                    : bookings.OrderBy(b => b.Auditorium.Name),

                _ => descending
                    ? bookings.OrderByDescending(b => b.BookingDate)
                    : bookings.OrderBy(b => b.BookingDate)
            };

        // STABLE SECONDARY SORT
        orderedBookings = orderedBookings.ThenByDescending(b => b.BookingId);

        // PAGINATION
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var items = await orderedBookings
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Include(b => b.User)
            .Include(b => b.Auditorium)
            .Include(b => b.Approver)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<T> ExecuteSerializableAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        try
        {
            var result = await operation(cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return result;
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<bool> LockAuditoriumAsync(
        int auditoriumId,
        CancellationToken cancellationToken = default)
    {
        var lockedId = await _context.Database
            .SqlQuery<int>($"""
                SELECT [AuditoriumId] AS [Value]
                FROM dbo.Auditoriums WITH (UPDLOCK, HOLDLOCK)
                WHERE [AuditoriumId] = {auditoriumId}
                """)
            .FirstOrDefaultAsync(cancellationToken);

        return lockedId != 0;
    }

    public Task<Auditorium?> GetAuditoriumAsync(
        int auditoriumId,
        CancellationToken cancellationToken = default)
    {
        return _context.Auditoriums
            .AsNoTracking()
            .FirstOrDefaultAsync(
                a => a.AuditoriumId == auditoriumId,
                cancellationToken);
    }

    public Task<User?> GetUserAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        return _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                u => u.UserId == userId,
                cancellationToken);
    }

    public Task<int?> GetBookingAuditoriumIdAsync(
        int bookingId,
        CancellationToken cancellationToken = default)
    {
        return _context.Bookings
            .AsNoTracking()
            .Where(b => b.BookingId == bookingId)
            .Select(b => (int?)b.AuditoriumId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<Booking?> GetByIdAsync(
        int bookingId,
        CancellationToken cancellationToken = default)
    {
        return _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Auditorium)
            .Include(b => b.Approver)
            .FirstOrDefaultAsync(
                b => b.BookingId == bookingId,
                cancellationToken);
    }

    public Task<Booking?> GetApprovedBookingAsync(
        int auditoriumId,
        DateOnly bookingDate,
        CancellationToken cancellationToken = default)
    {
        var date = bookingDate.ToDateTime(TimeOnly.MinValue);

        return _context.Bookings
            .AsNoTracking()
            .FirstOrDefaultAsync(
                b => b.AuditoriumId == auditoriumId
                     && b.BookingDate == date
                     && b.Status == "Approved",
                cancellationToken);
    }

    public Task<bool> IsDateUnavailableAsync(
        int auditoriumId,
        DateOnly bookingDate,
        CancellationToken cancellationToken = default)
    {
        return _context.AuditoriumAvailabilities
            .AsNoTracking()
            .AnyAsync(
                a => a.AuditoriumId == auditoriumId
                     && a.AvailabilityDate == bookingDate,
                cancellationToken);
    }

    public async Task AddAsync(
        Booking booking,
        CancellationToken cancellationToken = default)
    {
        await _context.Bookings.AddAsync(
            booking,
            cancellationToken);
    }

    public async Task<List<Booking>> GetBookingsForDateRangeAsync(
    int auditoriumId,
    DateOnly startDate,
    DateOnly endDate,
    CancellationToken cancellationToken = default)
    {
        var start = startDate.ToDateTime(TimeOnly.MinValue);
        var endExclusive = endDate.AddDays(1).ToDateTime(TimeOnly.MinValue);

        return await _context.Bookings
            .AsNoTracking()
            .Where(b =>
                b.AuditoriumId == auditoriumId &&
                b.BookingDate >= start &&
                b.BookingDate < endExclusive)
            .OrderBy(b => b.BookingDate)
            .ToListAsync(cancellationToken);
    }

    public Task<List<DateOnly>> GetUnavailableDatesAsync(
        int auditoriumId,
        DateOnly startDate,
        DateOnly endDate,
        CancellationToken cancellationToken = default)
    {
        return _context.AuditoriumAvailabilities
            .AsNoTracking()
            .Where(a =>
                a.AuditoriumId == auditoriumId &&
                a.AvailabilityDate >= startDate &&
                a.AvailabilityDate <= endDate)
            .Select(a => a.AvailabilityDate)
            .ToListAsync(cancellationToken);
    }

    public Task<AuditoriumAvailability?> GetUnavailableDateRecordAsync(
        int auditoriumId,
        DateOnly availabilityDate,
        CancellationToken cancellationToken = default)
    {
        return _context.AuditoriumAvailabilities
            .FirstOrDefaultAsync(
                a => a.AuditoriumId == auditoriumId &&
                     a.AvailabilityDate == availabilityDate,
                cancellationToken);
    }

    public async Task AddAvailabilityAsync(
        AuditoriumAvailability availability,
        CancellationToken cancellationToken = default)
    {
        await _context.AuditoriumAvailabilities.AddAsync(
            availability, cancellationToken);
    }

    public Task RemoveAvailabilityAsync(
        AuditoriumAvailability availability,
        CancellationToken cancellationToken = default)
    {
        _context.AuditoriumAvailabilities.Remove(availability);
        return Task.CompletedTask;
    }

    public Task<List<Booking>> GetBookingsByAuditoriumAdminIdAsync(
    int adminId,
    CancellationToken cancellationToken = default)
    {
        return _context.Bookings
            .AsNoTracking()
            .Include(b => b.User)
            .Include(b => b.Auditorium)
            .Include(b => b.Approver)
            .Where(b => b.Auditorium.AdminId == adminId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<List<Booking>> GetBookingsByUserIdAsync(
    int userId,
    CancellationToken cancellationToken = default)
    {
        return _context.Bookings
            .AsNoTracking()
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<List<AuditoriumAvailability>> GetUnavailableDateRecordsAsync(
    int auditoriumId,
    DateOnly startDate,
    DateOnly endDate,
    CancellationToken cancellationToken = default)
    {
        return _context.AuditoriumAvailabilities
            .AsNoTracking()
            .Where(a =>
                a.AuditoriumId == auditoriumId &&
                a.AvailabilityDate >= startDate &&
                a.AvailabilityDate <= endDate)
            .ToListAsync(cancellationToken);
    }



}