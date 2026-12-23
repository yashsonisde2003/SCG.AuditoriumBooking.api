
using Microsoft.EntityFrameworkCore;
using SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;
using SCG.AuditoriumBooking.api.Domain.Entities;
using System.Data;

namespace SCG.AuditoriumBooking.api.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<User?> FindByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return _context.Users.FirstOrDefaultAsync(
            user => user.Email.ToLower() == email.ToLower(),
            cancellationToken);
    }

    public async Task CreateAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        await _context.Users.AddAsync(user, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> HasActiveAuditoriumRequestAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return _context.AuditoriumRequests
            .AsNoTracking()
            .AnyAsync(
                request =>
                    request.Email.ToLower() == email.ToLower() &&
                    (request.Status == "Pending" ||
                     request.Status == "Approved"),
                cancellationToken);
    }

    public async Task CreateAuditoriumRequestAsync(
        AuditoriumRequest request,
        CancellationToken cancellationToken = default)
    {
        await _context.AuditoriumRequests.AddAsync(
            request,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }


    //audiAdmin Account handling by superadmin
    public async Task<List<AuditoriumRequest>> GetAuditoriumRequestsAsync(
    string? status,
    CancellationToken cancellationToken = default)
    {
        var query = _context.AuditoriumRequests
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        return await query
            .OrderByDescending(x => x.RequestedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task ApproveAuditoriumRequestAsync(
    int requestId,
    int reviewerUserId,
    CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        try
        {
            var request = await _context.AuditoriumRequests
                .FirstOrDefaultAsync(
                    x => x.RequestId == requestId,
                    cancellationToken);

            if (request is null)
                throw new KeyNotFoundException("Auditorium request not found.");

            if (request.Status != "Pending")
                throw new InvalidOperationException(
                    "This request has already been reviewed.");

            if (string.IsNullOrWhiteSpace(request.PasswordHash))
                throw new InvalidOperationException(
                    "The request does not contain a valid password hash.");

            var existingUser = await _context.Users
                .AnyAsync(
                    x => x.Email == request.Email,
                    cancellationToken);

            if (existingUser)
                throw new InvalidOperationException(
                    "An account already exists with this email address.");

            // 1. Create the Auditorium Admin account.
            var user = new User
            {
                Name = request.AdminName,
                Email = request.Email,
                PasswordHash = request.PasswordHash,
                RoleName = "AuditoriumAdmin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = reviewerUserId
            };

            await _context.Users.AddAsync(user, cancellationToken);

            // Generate UserId before creating the auditorium.
            await _context.SaveChangesAsync(cancellationToken);

            // 2. Create the auditorium.
            var auditorium = new Auditorium
            {
                Name = request.AuditoriumName,
                AdminId = user.UserId,
                Location = request.Location,
                Capacity = request.Capacity,
                Description = request.Description,
                ImagePath1 = null,
                ImagePath2 = null,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = reviewerUserId
            };

            await _context.Auditoriums.AddAsync(
                auditorium,
                cancellationToken);

            // 3. Update the request.
            request.Status = "Approved";
            request.ReviewedByUserId = reviewerUserId;
            request.ReviewedAt = DateTime.UtcNow;
            request.PasswordHash = null;

            await _context.SaveChangesAsync(cancellationToken);

            // 4. Commit all operations.
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }


    }
    public async Task RejectAuditoriumRequestAsync(
        int requestId,
        int reviewerUserId,
        string? remarks,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        try
        {
            var request = await _context.AuditoriumRequests
                .FirstOrDefaultAsync(
                    x => x.RequestId == requestId,
                    cancellationToken);

            if (request is null)
                throw new KeyNotFoundException("Auditorium request not found.");

            if (request.Status != "Pending")
                throw new InvalidOperationException(
                    "This request has already been reviewed.");

            request.Status = "Rejected";
            request.ReviewedByUserId = reviewerUserId;
            request.ReviewedAt = DateTime.UtcNow;
            request.Remarks = remarks?.Trim();
            request.PasswordHash = null;

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }

    }

    public async Task<List<User>> GetAllUsersAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AsNoTracking()
            .OrderBy(user => user.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<User?> FindByIdAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(
                user => user.UserId == userId,
                cancellationToken);
    }

    public async Task UpdateAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        _context.Users.Update(user);

        await _context.SaveChangesAsync(cancellationToken);
    }

}

