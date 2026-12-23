using SCG.AuditoriumBooking.api.Domain.Entities;

namespace SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;

public interface IAuditoriumRepository
{
    Task<IReadOnlyList<Auditorium>> GetActiveAuditoriumsAsync(
        CancellationToken cancellationToken = default);

    Task<Auditorium?> GetActiveAuditoriumByIdAsync(
        int auditoriumId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Auditorium>> GetAllAuditoriumsAsync(
        CancellationToken cancellationToken = default);

    Task<Auditorium?> GetAuditoriumByIdAsync(
        int auditoriumId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Auditorium>> GetAuditoriumsByAdminIdAsync(
        int adminId,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Auditorium auditorium,
        CancellationToken cancellationToken = default);
}