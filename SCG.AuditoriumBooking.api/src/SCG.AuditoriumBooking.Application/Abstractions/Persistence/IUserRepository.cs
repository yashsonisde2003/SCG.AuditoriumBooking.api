
using SCG.AuditoriumBooking.api.Domain.Entities;

namespace SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;

public interface IUserRepository
{


    Task<List<User>> GetAllUsersAsync(
    CancellationToken cancellationToken = default);

    Task<User?> FindByIdAsync(
        int userId,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        User user,
        CancellationToken cancellationToken = default);
    Task<User?> FindByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task CreateAsync(
        User user,
        CancellationToken cancellationToken = default);

    Task<bool> HasActiveAuditoriumRequestAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task CreateAuditoriumRequestAsync(
        AuditoriumRequest request,
        CancellationToken cancellationToken = default);

    Task<List<AuditoriumRequest>> GetAuditoriumRequestsAsync(
    string? status,
    CancellationToken cancellationToken = default);

    Task ApproveAuditoriumRequestAsync(
        int requestId,
        int reviewerUserId,
        CancellationToken cancellationToken = default);

    Task RejectAuditoriumRequestAsync(
        int requestId,
        int reviewerUserId,
        string? remarks,
        CancellationToken cancellationToken = default);

}
