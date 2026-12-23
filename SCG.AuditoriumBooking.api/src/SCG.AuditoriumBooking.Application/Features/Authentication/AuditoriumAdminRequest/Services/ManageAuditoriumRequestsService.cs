using SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;
using SCG.AuditoriumBooking.api.Application.Features.AuditoriumRequests.DTOs;

namespace SCG.AuditoriumBooking.Application.Features.Authentication.AuditoriumAdminRequest.Services;

public sealed class ManageAuditoriumRequestsService
{
    private readonly IUserRepository _users;

    public ManageAuditoriumRequestsService(IUserRepository users)
    {
        _users = users;
    }

    public async Task<List<AuditoriumRequestResponse>> GetRequestsAsync(
        string? status,
        CancellationToken cancellationToken = default)
    {
        var requests = await _users.GetAuditoriumRequestsAsync(
            status,
            cancellationToken);

        return requests.Select(request => new AuditoriumRequestResponse
        {
            RequestId = request.RequestId,
            AdminName = request.AdminName,
            Email = request.Email,
            ContactNumber = request.ContactNumber,
            AuditoriumName = request.AuditoriumName,
            Location = request.Location,
            Capacity = request.Capacity,
            Description = request.Description,
            Status = request.Status,
            RequestedAt = request.RequestedAt,
            Remarks = request.Remarks
        }).ToList();
    }

    public Task ApproveAsync(
        int requestId,
        int reviewerUserId,
        CancellationToken cancellationToken = default)
    {
        return _users.ApproveAuditoriumRequestAsync(
            requestId,
            reviewerUserId,
            cancellationToken);
    }

    public Task RejectAsync(
        int requestId,
        int reviewerUserId,
        string? remarks,
        CancellationToken cancellationToken = default)
    {
        return _users.RejectAuditoriumRequestAsync(
            requestId,
            reviewerUserId,
            remarks,
            cancellationToken);
    }
}