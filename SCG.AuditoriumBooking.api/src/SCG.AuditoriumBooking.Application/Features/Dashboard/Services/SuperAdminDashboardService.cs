using SCG.AuditoriumBooking.api.Application.Features.Dashboard.DTOs;


namespace SCG.AuditoriumBooking.api.Application.Features.Dashboard.Services;

public sealed class SuperAdminDashboardService : ISuperAdminDashboardService
{
    private readonly ISuperAdminDashboardRepository _repository;

    public SuperAdminDashboardService(
        ISuperAdminDashboardRepository repository)
    {
        _repository = repository;
    }

    public Task<SuperAdminDashboardResponseDto> GetDashboardDataAsync(
        CancellationToken cancellationToken = default)
    {
        return _repository.GetDashboardDataAsync(cancellationToken);
    }
}