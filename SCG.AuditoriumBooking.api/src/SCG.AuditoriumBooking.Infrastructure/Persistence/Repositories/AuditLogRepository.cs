
using Microsoft.EntityFrameworkCore;
using SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;
using SCG.AuditoriumBooking.api.Domain.Entities;
using SCG.AuditoriumBooking.api.Infrastructure.Persistence;
using SCG.AuditoriumBooking.Application.Features.AuditLogs.DTOs;

namespace SCG.AuditoriumBooking.api.Infrastructure.Persistence.Repositories;

public sealed class AuditLogRepository : IAuditLogRepository
{
    private readonly AppDbContext _context;

    public AuditLogRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<AuditLogResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        // Query 1: Fetch audit records.
        var auditLogs = await _context.AuditLogs
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

        if (auditLogs.Count == 0)
        {
            return Array.Empty<AuditLogResponse>();
        }

        // Extract distinct UserIds.
        var userIds = auditLogs
            .Where(x => x.UserId.HasValue)
            .Select(x => x.UserId!.Value)
            .Distinct()
            .ToList();

        // Query 2: Fetch user names separately.
        var users = userIds.Count == 0
            ? new Dictionary<int, string>()
            : await _context.Users
                .AsNoTracking()
                .Where(x => userIds.Contains(x.UserId))
                .Select(x => new
                {
                    x.UserId,
                    x.Name
                })
                .ToDictionaryAsync(
                    x => x.UserId,
                    x => x.Name,
                    cancellationToken);

        // Map audit records and user names.
        var response = auditLogs.Select(log =>
        {
            var userName = "Anonymous";

            if (log.UserId.HasValue)
            {
                userName = users.TryGetValue(
                    log.UserId.Value,
                    out var name)
                    ? name
                    : "Unknown User";
            }

            return new AuditLogResponse
            {
                AuditLogId = log.AuditLogId,
                UserId = log.UserId,
                UserName = userName,
                Action = log.Action,
                Status = log.Status,
                Description = log.Description,
                CreatedAt = log.CreatedAt
            };
        }).ToList();

        return response;
    }


    public async Task AddAsync(
        AuditLog auditLog,
        CancellationToken cancellationToken = default)
    {
        await _context.AuditLogs.AddAsync(
            auditLog,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

}
