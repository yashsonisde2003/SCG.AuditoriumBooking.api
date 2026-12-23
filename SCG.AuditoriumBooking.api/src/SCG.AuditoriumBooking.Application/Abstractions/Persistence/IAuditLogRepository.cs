
using SCG.AuditoriumBooking.api.Domain.Entities;
using SCG.AuditoriumBooking.Application.Features.AuditLogs.DTOs;
using SCG.AuditoriumBooking.Application.Features.AuditLogs.Services;

namespace SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;

public interface IAuditLogRepository
{
    Task<IReadOnlyList<AuditLogResponse>> GetAllAsync(
        CancellationToken cancellationToken);

    Task AddAsync(
        AuditLog auditLog,
        CancellationToken cancellationToken = default);
}
