using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCG.AuditoriumBooking.api.Application.Features.Dashboard.Services;

namespace SCG.AuditoriumBooking.api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = "SuperAdmin")]
public class DashboardController : ControllerBase
{
    private readonly ISuperAdminDashboardService _dashboardService;

    public DashboardController(
        ISuperAdminDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("super-admin")]
    public async Task<IActionResult> GetSuperAdminDashboard(
        CancellationToken cancellationToken)
    {
        var result = await _dashboardService.GetDashboardDataAsync(
            cancellationToken);

        return Ok(new
        {
            Message = "Dashboard data retrieved successfully.",
            Data = result
        });
    }
}