
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCG.AuditoriumBooking.Application.Features.AuditLogs.Services;

namespace SCG.AuditoriumBooking.api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin")]
public sealed class AuditLogsController : ControllerBase
{
    private readonly GetAuditLogsService _getAuditLogsService;

    public AuditLogsController(
        GetAuditLogsService getAuditLogsService)
    {
        _getAuditLogsService = getAuditLogsService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var auditLogs = await _getAuditLogsService.ExecuteAsync(
            cancellationToken);

        return Ok(auditLogs);
    }
}
