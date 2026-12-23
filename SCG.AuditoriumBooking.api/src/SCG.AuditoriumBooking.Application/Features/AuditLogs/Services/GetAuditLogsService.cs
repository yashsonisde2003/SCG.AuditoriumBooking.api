using SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;
using SCG.AuditoriumBooking.Application.Features.AuditLogs.DTOs;

namespace SCG.AuditoriumBooking.Application.Features.AuditLogs.Services;

public sealed class GetAuditLogsService
{
    private readonly IAuditLogRepository _auditLogRepository;

    public GetAuditLogsService(
        IAuditLogRepository auditLogRepository)
    {
        _auditLogRepository = auditLogRepository;
    }

    public async Task<IReadOnlyList<AuditLogResponse>> ExecuteAsync(
        CancellationToken cancellationToken)
    {
        return await _auditLogRepository.GetAllAsync(
            cancellationToken);
    }
}
