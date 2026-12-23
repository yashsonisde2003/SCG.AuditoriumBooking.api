
using SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;
using SCG.AuditoriumBooking.api.Application.Features.UserManagement.DTOs;
using SCG.AuditoriumBooking.api.Domain.Entities;

namespace SCG.AuditoriumBooking.Application.Features.UserManagement.Services;

public sealed class UserManagementService
{
    private const string SuperAdminRole = "SuperAdmin";

    private readonly IUserRepository _userRepository;

    public UserManagementService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<List<UserManagementResponse>> GetAllUsersAsync(
        string currentUserRole,
        CancellationToken cancellationToken = default)
    {
        EnsureSuperAdmin(currentUserRole);

        var users = await _userRepository.GetAllUsersAsync(
            cancellationToken);

        return users
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<UserManagementResponse> UpdateUserStatusAsync(
        int targetUserId,
        bool isActive,
        int performedByUserId,
        string currentUserRole,
        CancellationToken cancellationToken = default)
    {
        EnsureSuperAdmin(currentUserRole);

        var user = await _userRepository.FindByIdAsync(
            targetUserId,
            cancellationToken);

        if (user is null)
        {
            throw new KeyNotFoundException("User account was not found.");
        }

        // SuperAdmin accounts cannot be modified through this module.
        if (string.Equals(
                user.RoleName,
                SuperAdminRole,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "SuperAdmin accounts cannot be activated or deactivated through User Management.");
        }

        // Avoid unnecessary database updates.
        if (user.IsActive == isActive)
        {
            return MapToResponse(user);
        }

        user.IsActive = isActive;
        user.ModifiedAt = DateTime.UtcNow;
        user.ModifiedBy = performedByUserId;

        await _userRepository.UpdateAsync(
            user,
            cancellationToken);

        return MapToResponse(user);
    }

    private static void EnsureSuperAdmin(string role)
    {
        if (!string.Equals(
                role,
                SuperAdminRole,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException(
                "Only SuperAdmin can manage user accounts.");
        }
    }

    private static UserManagementResponse MapToResponse(User user)
    {
        return new UserManagementResponse
        {
            UserId = user.UserId,
            Name = user.Name,
            Email = user.Email,
            RoleName = user.RoleName,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            ModifiedAt = user.ModifiedAt
        };
    }
}
