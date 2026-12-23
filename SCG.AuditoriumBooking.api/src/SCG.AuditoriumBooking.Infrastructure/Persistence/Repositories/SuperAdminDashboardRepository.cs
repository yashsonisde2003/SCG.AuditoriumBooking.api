using Microsoft.EntityFrameworkCore;
using SCG.AuditoriumBooking.api.Application.Features.Dashboard.DTOs;
using SCG.AuditoriumBooking.api.Application.Features.Dashboard.Services;
using SCG.AuditoriumBooking.api.Infrastructure.Persistence;

namespace SCG.AuditoriumBooking.api.Infrastructure.Persistence.Repositories;

public sealed class SuperAdminDashboardRepository
    : ISuperAdminDashboardRepository
{
    private readonly AppDbContext _context;

    public SuperAdminDashboardRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SuperAdminDashboardResponseDto> GetDashboardDataAsync(
        CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;
        var currentMonth = new DateTime(today.Year, today.Month, 1);

        var twelveMonthsAgo = currentMonth.AddMonths(-11);
        var thirtyDaysAgo = today.AddDays(-29);

        // --------------------------------------------
        // OVERVIEW COUNTS
        // --------------------------------------------

        var overview = new DashboardOverviewDto
        {
            TotalUsers = await _context.Users
                .CountAsync(cancellationToken),

            ActiveUsers = await _context.Users
                .CountAsync(x => x.IsActive, cancellationToken),

            InactiveUsers = await _context.Users
                .CountAsync(x => !x.IsActive, cancellationToken),

            TotalAuditoriums = await _context.Auditoriums
                .CountAsync(cancellationToken),

            ActiveAuditoriums = await _context.Auditoriums
                .CountAsync(x => x.IsActive, cancellationToken),

            InactiveAuditoriums = await _context.Auditoriums
                .CountAsync(x => !x.IsActive, cancellationToken),

            TotalBookings = await _context.Bookings
                .CountAsync(cancellationToken),

            PendingBookings = await _context.Bookings
                .CountAsync(x => x.Status == "Pending", cancellationToken),

            ApprovedBookings = await _context.Bookings
                .CountAsync(x => x.Status == "Approved", cancellationToken),

            RejectedBookings = await _context.Bookings
                .CountAsync(x => x.Status == "Rejected", cancellationToken),

            TotalAuditoriumRequests = await _context.AuditoriumRequests
                .CountAsync(cancellationToken),

            PendingAuditoriumRequests = await _context.AuditoriumRequests
                .CountAsync(x => x.Status == "Pending", cancellationToken),

            ApprovedAuditoriumRequests = await _context.AuditoriumRequests
                .CountAsync(x => x.Status == "Approved", cancellationToken),

            RejectedAuditoriumRequests = await _context.AuditoriumRequests
                .CountAsync(x => x.Status == "Rejected", cancellationToken),

            TotalAuditActivities = await _context.AuditLogs
                .CountAsync(cancellationToken),

            SuccessfulAuditActivities = await _context.AuditLogs
                .CountAsync(x => x.Status == "Success", cancellationToken),

            FailedAuditActivities = await _context.AuditLogs
    .CountAsync(x => x.Status == "Failure", cancellationToken)
        };

        // --------------------------------------------
        // USER ROLE DISTRIBUTION
        // --------------------------------------------

        var userRoles = await _context.Users
            .AsNoTracking()
            .GroupBy(x => x.RoleName)
            .Select(group => new DashboardChartItemDto
            {
                Label = group.Key,
                Value = group.Count()
            })
            .ToListAsync(cancellationToken);

        // --------------------------------------------
        // BOOKING STATUS DISTRIBUTION
        // --------------------------------------------

        var bookingStatuses = await _context.Bookings
            .AsNoTracking()
            .GroupBy(x => x.Status)
            .Select(group => new DashboardChartItemDto
            {
                Label = group.Key,
                Value = group.Count()
            })
            .ToListAsync(cancellationToken);

        // --------------------------------------------
        // MONTHLY BOOKING TRENDS
        // --------------------------------------------

        var monthlyBookingData = await _context.Bookings
            .AsNoTracking()
            .Where(x =>
                x.BookingDate >= twelveMonthsAgo &&
                x.BookingDate < currentMonth.AddMonths(1))
            .GroupBy(x => new
            {
                x.BookingDate.Year,
                x.BookingDate.Month
            })
            .Select(group => new
            {
                group.Key.Year,
                group.Key.Month,
                Count = group.Count()
            })
            .ToListAsync(cancellationToken);

        var monthlyBookings = Enumerable.Range(0, 12)
            .Select(offset =>
            {
                var month = twelveMonthsAgo.AddMonths(offset);

                var count = monthlyBookingData
                    .FirstOrDefault(x =>
                        x.Year == month.Year &&
                        x.Month == month.Month)?.Count ?? 0;

                return new DashboardChartItemDto
                {
                    Label = month.ToString("MMM yyyy"),
                    Value = count
                };
            })
            .ToList();

        // --------------------------------------------
        // AUDITORIUM STATUS
        // --------------------------------------------

        var auditoriumStatuses = new List<DashboardChartItemDto>
        {
            new()
            {
                Label = "Active",
                Value = overview.ActiveAuditoriums
            },
            new()
            {
                Label = "Inactive",
                Value = overview.InactiveAuditoriums
            }
        };

        // --------------------------------------------
        // AUDITORIUM REQUEST STATUS
        // --------------------------------------------

        var requestStatuses = await _context.AuditoriumRequests
            .AsNoTracking()
            .GroupBy(x => x.Status)
            .Select(group => new DashboardChartItemDto
            {
                Label = group.Key,
                Value = group.Count()
            })
            .ToListAsync(cancellationToken);

        // --------------------------------------------
        // AUDIT STATUS DISTRIBUTION
        // --------------------------------------------

        var auditStatuses = await _context.AuditLogs
            .AsNoTracking()
            .GroupBy(x => x.Status)
            .Select(group => new DashboardChartItemDto
            {
                Label = group.Key,
                Value = group.Count()
            })
            .ToListAsync(cancellationToken);

        // --------------------------------------------
        // DAILY AUDIT ACTIVITY - LAST 30 DAYS
        // --------------------------------------------

        var dailyAuditData = await _context.AuditLogs
            .AsNoTracking()
            .Where(x => x.CreatedAt >= thirtyDaysAgo)
            .GroupBy(x => x.CreatedAt.Date)
            .Select(group => new
            {
                Date = group.Key,
                Count = group.Count()
            })
            .ToListAsync(cancellationToken);

        var dailyAuditActivities = Enumerable.Range(0, 30)
            .Select(offset =>
            {
                var date = thirtyDaysAgo.AddDays(offset);

                var count = dailyAuditData
                    .FirstOrDefault(x => x.Date == date)?.Count ?? 0;

                return new DashboardChartItemDto
                {
                    Label = date.ToString("dd MMM"),
                    Value = count
                };
            })
            .ToList();

        // --------------------------------------------
        // FINAL RESPONSE
        // --------------------------------------------

        return new SuperAdminDashboardResponseDto
        {
            Overview = overview,

            UserRoleDistribution = userRoles,

            BookingStatusDistribution = bookingStatuses,

            MonthlyBookings = monthlyBookings,

            AuditoriumStatusDistribution = auditoriumStatuses,

            AuditoriumRequestStatusDistribution = requestStatuses,

            AuditStatusDistribution = auditStatuses,

            DailyAuditActivities = dailyAuditActivities
        };
    }
}