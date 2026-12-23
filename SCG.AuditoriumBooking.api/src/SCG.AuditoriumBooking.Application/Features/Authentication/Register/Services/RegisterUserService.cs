
using Microsoft.AspNetCore.Identity;
using SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;
using SCG.AuditoriumBooking.api.Domain.Entities;
using SCG.AuditoriumBooking.Application.Features.Authentication.AuditoriumAdminRequest.DTOs;
using SCG.AuditoriumBooking.Application.Features.Authentication.Register.DTOs;
//using SCG.AuditoriumBooking.api.Infrastructure.Persistence.Repositories;

namespace SCG.AuditoriumBooking.Application.Features.Authentication.Register.Services;

public sealed class RegisterUserService
{
    private const string DefaultRole = "User";

    private readonly IUserRepository _users;
    private readonly IPasswordHasher<User> _passwordHasher;

    public RegisterUserService(
        IUserRepository users,
        IPasswordHasher<User> passwordHasher)
    {
        _users = users;
        _passwordHasher = passwordHasher;
    }

    public async Task<RegisterUserResponse?> RegisterAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken = default)
    {

        var name = request.Name.Trim();
        var email = request.Email.Trim().ToLowerInvariant();


        if (request.Password != request.ConfirmPassword)
        {
            throw new ArgumentException("Passwords do not match.");
        }

        var existingUser = await _users.FindByEmailAsync(
            email,
            cancellationToken);

        if (existingUser is not null)
        {
            return null;
        }


        var user = new User
        {
            Name = name,
            Email = email,
            RoleName = DefaultRole,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = null
        };


        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            request.Password);

        await _users.CreateAsync(user, cancellationToken);


        return new RegisterUserResponse
        {
            UserId = user.UserId,
            Name = user.Name,
            Email = user.Email,
            Message = "Account registered successfully."
        };
    }



    public async Task<AuditoriumAdminRequestResponse>
        SubmitAuditoriumAdminRequestAsync(
            AuditoriumAdminRequestDto request,
            CancellationToken cancellationToken = default)
    {

        if (request.Password != request.ConfirmPassword)
        {
            throw new ArgumentException("Passwords do not match.");
        }

        var email = request.Email.Trim().ToLowerInvariant();

        // Check whether the email already has a registered account.
        var existingUser = await _users.FindByEmailAsync(
            email,
            cancellationToken);

        if (existingUser is not null)
        {
            throw new ArgumentException(
                "An account with this email address already exists.");
        }

        // Check whether an active application already exists.
        var existingRequest =
            await _users.HasActiveAuditoriumRequestAsync(
                email,
                cancellationToken);

        if (existingRequest)
        {
            throw new ArgumentException(
                "An active auditorium registration request already exists for this email address.");
        }

        // Create a temporary User object for password hashing only.
        // This object will NOT be inserted into Users.
        var userForHashing = new User
        {
            Name = request.AdminName.Trim(),
            Email = email,
            RoleName = "AuditoriumAdmin"
        };

        var passwordHash = _passwordHasher.HashPassword(
            userForHashing,
            request.Password);

        var auditoriumRequest = new AuditoriumRequest
        {
            AdminName = request.AdminName.Trim(),
            Email = email,
            ContactNumber = request.ContactNumber.Trim(),
            PasswordHash = passwordHash,

            AuditoriumName = request.AuditoriumName.Trim(),
            Location = request.Location?.Trim(),
            Capacity = request.Capacity,
            Description = request.Description?.Trim(),

            Status = "Pending",
            RequestedAt = DateTime.UtcNow
        };

        await _users.CreateAuditoriumRequestAsync(
            auditoriumRequest,
            cancellationToken);

        return new AuditoriumAdminRequestResponse
        {
            RequestId = auditoriumRequest.RequestId,
            Status = "Pending",
            Message = "Your auditorium registration request has been submitted successfully and is awaiting SuperAdmin approval."
        };
    }

}

