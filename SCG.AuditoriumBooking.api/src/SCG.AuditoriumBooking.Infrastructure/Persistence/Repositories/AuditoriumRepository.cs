
using Microsoft.EntityFrameworkCore;
using SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;
using SCG.AuditoriumBooking.api.Domain.Entities;
using SCG.AuditoriumBooking.api.Infrastructure.Persistence;

namespace SCG.AuditoriumBooking.api.Infrastructure.Persistence.Repositories;

public sealed class AuditoriumRepository : IAuditoriumRepository
{
    private readonly AppDbContext _context;

    public AuditoriumRepository(AppDbContext context)
    {
        _context = context;
    }

    // Public: Get all active auditoriums
    public async Task<IReadOnlyList<Auditorium>> GetActiveAuditoriumsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Auditoriums
            .AsNoTracking()
            .Include(a => a.Admin)
            .Where(a => a.IsActive && a.Admin.IsActive)
            .OrderBy(a => a.Name)
            .ToListAsync(cancellationToken);
    }

    // Public: Get one active auditorium
    public async Task<Auditorium?> GetActiveAuditoriumByIdAsync(
        int auditoriumId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Auditoriums
            .AsNoTracking()
            .Include(a => a.Admin)
            .FirstOrDefaultAsync(
                a => a.AuditoriumId == auditoriumId
                     && a.IsActive
                     && a.Admin.IsActive,
                cancellationToken);
    }

    // Management: Get all auditoriums
    public async Task<IReadOnlyList<Auditorium>> GetAllAuditoriumsAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Auditoriums
            .AsNoTracking()
            .Include(a => a.Admin)
            .OrderBy(a => a.Name)
            .ToListAsync(cancellationToken);
    }

    // Management: Get auditorium by ID
    public async Task<Auditorium?> GetAuditoriumByIdAsync(
        int auditoriumId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Auditoriums
            .Include(a => a.Admin)
            .FirstOrDefaultAsync(
                a => a.AuditoriumId == auditoriumId,
                cancellationToken);
    }

    // Auditorium Admin: Get their own auditoriums
    public async Task<IReadOnlyList<Auditorium>> GetAuditoriumsByAdminIdAsync(
        int adminId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Auditoriums
            .AsNoTracking()
            .Include(a => a.Admin)
            .Where(a => a.AdminId == adminId)
            .OrderBy(a => a.Name)
            .ToListAsync(cancellationToken);
    }

    // Save changes to an existing auditorium
    public async Task UpdateAsync(
        Auditorium auditorium,
        CancellationToken cancellationToken = default)
    {
        if (_context.Entry(auditorium).State == EntityState.Detached)
        {
            _context.Auditoriums.Update(auditorium);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}
