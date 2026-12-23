namespace SCG.AuditoriumBooking.api.Application.Features.Dashboard.DTOs;

public class SuperAdminDashboardResponseDto
{
    public DashboardOverviewDto Overview { get; set; } = new();

    public List<DashboardChartItemDto> UserRoleDistribution { get; set; } = [];

    public List<DashboardChartItemDto> BookingStatusDistribution { get; set; } = [];

    public List<DashboardChartItemDto> MonthlyBookings { get; set; } = [];

    public List<DashboardChartItemDto> AuditoriumStatusDistribution { get; set; } = [];

    public List<DashboardChartItemDto> AuditoriumRequestStatusDistribution { get; set; } = [];

    public List<DashboardChartItemDto> AuditStatusDistribution { get; set; } = [];

    public List<DashboardChartItemDto> DailyAuditActivities { get; set; } = [];
}