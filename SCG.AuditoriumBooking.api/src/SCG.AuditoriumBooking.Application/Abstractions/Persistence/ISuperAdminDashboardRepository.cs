using SCG.AuditoriumBooking.api.Application.Features.Dashboard.DTOs;

namespace SCG.AuditoriumBooking.api.Application.Features.Dashboard.Services;

public interface ISuperAdminDashboardRepository
{
    Task<SuperAdminDashboardResponseDto> GetDashboardDataAsync(
        CancellationToken cancellationToken = default);
}