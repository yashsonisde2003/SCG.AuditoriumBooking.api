namespace SCG.AuditoriumBooking.api.Application.Features.Dashboard.DTOs;

public class DashboardOverviewDto
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int InactiveUsers { get; set; }

    public int TotalAuditoriums { get; set; }
    public int ActiveAuditoriums { get; set; }
    public int InactiveAuditoriums { get; set; }

    public int TotalBookings { get; set; }
    public int PendingBookings { get; set; }
    public int ApprovedBookings { get; set; }
    public int RejectedBookings { get; set; }

    public int TotalAuditoriumRequests { get; set; }
    public int PendingAuditoriumRequests { get; set; }
    public int ApprovedAuditoriumRequests { get; set; }
    public int RejectedAuditoriumRequests { get; set; }

    public int TotalAuditActivities { get; set; }
    public int SuccessfulAuditActivities { get; set; }
    public int FailedAuditActivities { get; set; }
}