using SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;
using SCG.AuditoriumBooking.api.Application.Features.Auditoriums.DTOs;
using SCG.AuditoriumBooking.api.Domain.Entities;
using SCG.AuditoriumBooking.api.Application.Abstractions.Storage;
using System.IO;

namespace SCG.AuditoriumBooking.Application.Features.Auditoriums.Services;

public sealed class AuditoriumService
{
    private readonly IAuditoriumRepository _auditoriumRepository;
    private readonly IAuditoriumImageStorage _imageStorage;


    // SuperAdmin: Activate or deactivate an auditorium
    public async Task<AuditoriumResponse?> UpdateAuditoriumStatusAsync(
        int auditoriumId,
        int superAdminId,
        UpdateAuditoriumStatusRequest request,
        CancellationToken cancellationToken = default)
    {
        var auditorium =
            await _auditoriumRepository.GetAuditoriumByIdAsync(
                auditoriumId, cancellationToken);

        if (auditorium is null)
        {
            return null;
        }

        auditorium.IsActive = request.IsActive;
        auditorium.ModifiedAt = DateTime.UtcNow;
        auditorium.ModifiedBy = superAdminId;

        await _auditoriumRepository.UpdateAsync(
            auditorium, cancellationToken);

        return MapToResponse(auditorium);
    }



    public AuditoriumService(
     IAuditoriumRepository auditoriumRepository,
     IAuditoriumImageStorage imageStorage)
    {
        _auditoriumRepository = auditoriumRepository;
        _imageStorage = imageStorage;
    }

    // Public: Get all active auditoriums
    public async Task<IReadOnlyList<AuditoriumResponse>>
        GetActiveAuditoriumsAsync(CancellationToken cancellationToken = default)
    {
        var auditoriums =
            await _auditoriumRepository.GetActiveAuditoriumsAsync(cancellationToken);

        return auditoriums.Select(MapToResponse).ToList();
    }

    // Public: Get one active auditorium
    public async Task<AuditoriumResponse?> GetActiveAuditoriumByIdAsync(
        int auditoriumId,
        CancellationToken cancellationToken = default)
    {
        var auditorium =
            await _auditoriumRepository.GetActiveAuditoriumByIdAsync(
                auditoriumId, cancellationToken);

        return auditorium is null ? null : MapToResponse(auditorium);
    }

    // SuperAdmin: Get all auditoriums
    // AuditoriumAdmin: Get only their own auditoriums
    public async Task<IReadOnlyList<AuditoriumResponse>>
        GetManagementAuditoriumsAsync(
            string role,
            int userId,
            CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Auditorium> auditoriums;

        if (role == "SuperAdmin")
        {
            auditoriums =
                await _auditoriumRepository.GetAllAuditoriumsAsync(cancellationToken);
        }
        else if (role == "AuditoriumAdmin")
        {
            auditoriums =
                await _auditoriumRepository.GetAuditoriumsByAdminIdAsync(
                    userId, cancellationToken);
        }
        else
        {
            throw new UnauthorizedAccessException(
                "You are not authorized to manage auditoriums.");
        }

        return auditoriums.Select(MapToResponse).ToList();
    }

    // SuperAdmin: Any auditorium
    // AuditoriumAdmin: Only their own auditorium
    public async Task<AuditoriumResponse?> GetManagementAuditoriumByIdAsync(
        int auditoriumId,
        string role,
        int userId,
        CancellationToken cancellationToken = default)
    {
        var auditorium =
            await _auditoriumRepository.GetAuditoriumByIdAsync(
                auditoriumId, cancellationToken);

        if (auditorium is null)
            return null;

        if (role == "AuditoriumAdmin" && auditorium.AdminId != userId)
        {
            throw new UnauthorizedAccessException(
                "You are not authorized to access this auditorium.");
        }

        if (role != "SuperAdmin" && role != "AuditoriumAdmin")
        {
            throw new UnauthorizedAccessException(
                "You are not authorized to access auditorium management.");
        }

        return MapToResponse(auditorium);
    }

    private static AuditoriumResponse MapToResponse(Auditorium auditorium)
    {
        return new AuditoriumResponse
        {
            AuditoriumId = auditorium.AuditoriumId,
            Name = auditorium.Name,
            Location = auditorium.Location,
            Capacity = auditorium.Capacity,
            Description = auditorium.Description,
            ImagePath1 = auditorium.ImagePath1,
            ImagePath2 = auditorium.ImagePath2,
            IsActive = auditorium.IsActive
        };
    }



    // Auditorium Admin: Update their own auditorium details
    public async Task<AuditoriumResponse?> UpdateAuditoriumAsync(
        int auditoriumId,
        int adminId,
        UpdateAuditoriumRequest request,
        CancellationToken cancellationToken = default)
    {
        var auditorium =
            await _auditoriumRepository.GetAuditoriumByIdAsync(
                auditoriumId, cancellationToken);

        if (auditorium is null)
        {
            return null;
        }

        // Verify auditorium ownership
        if (auditorium.AdminId != adminId)
        {
            throw new UnauthorizedAccessException(
                "You are not authorized to update this auditorium.");
        }

        auditorium.Name = request.Name.Trim();
        auditorium.Location = request.Location?.Trim();
        auditorium.Capacity = request.Capacity;
        auditorium.Description = request.Description?.Trim();

        auditorium.ModifiedAt = DateTime.UtcNow;
        auditorium.ModifiedBy = adminId;

        await _auditoriumRepository.UpdateAsync(
            auditorium, cancellationToken);

        return MapToResponse(auditorium);
    }


    public async Task<AuditoriumResponse?> UploadAuditoriumImagesAsync(
        int auditoriumId,
        int adminId,
        Stream? image1Stream,
        string? image1FileName,
        long image1Size,
        Stream? image2Stream,
        string? image2FileName,
        long image2Size,
        CancellationToken cancellationToken = default)
    {
        if (image1Stream is null && image2Stream is null)
        {
            throw new ArgumentException(
                "At least one auditorium image must be provided.");
        }

        var auditorium =
            await _auditoriumRepository.GetAuditoriumByIdAsync(
                auditoriumId, cancellationToken);

        if (auditorium is null)
            return null;

        if (auditorium.AdminId != adminId)
        {
            throw new UnauthorizedAccessException(
                "You are not authorized to update these auditorium images.");
        }

        const long maxFileSize = 200 * 1024;

        string? newPath1 = null;
        string? newPath2 = null;

        var oldPath1 = auditorium.ImagePath1;
        var oldPath2 = auditorium.ImagePath2;

        try
        {
            if (image1Stream is not null)
            {
                var extension1 = await ValidateImageAsync(
                    image1Stream, image1FileName!, image1Size, maxFileSize);

                newPath1 = await _imageStorage.SaveAsync(
                    image1Stream, extension1, cancellationToken);
            }

            if (image2Stream is not null)
            {
                var extension2 = await ValidateImageAsync(
                    image2Stream, image2FileName!, image2Size, maxFileSize);

                newPath2 = await _imageStorage.SaveAsync(
                    image2Stream, extension2, cancellationToken);
            }

            if (newPath1 is not null)
                auditorium.ImagePath1 = newPath1;

            if (newPath2 is not null)
                auditorium.ImagePath2 = newPath2;

            auditorium.ModifiedAt = DateTime.UtcNow;
            auditorium.ModifiedBy = adminId;

            await _auditoriumRepository.UpdateAsync(
                auditorium, cancellationToken);
        }
        catch
        {
            if (newPath1 is not null)
                await _imageStorage.DeleteAsync(newPath1, cancellationToken);

            if (newPath2 is not null)
                await _imageStorage.DeleteAsync(newPath2, cancellationToken);

            throw;
        }

        // Remove replaced files only after database update succeeds.
        if (newPath1 is not null)
            await _imageStorage.DeleteAsync(oldPath1, cancellationToken);

        if (newPath2 is not null)
            await _imageStorage.DeleteAsync(oldPath2, cancellationToken);

        return MapToResponse(auditorium);
    }

    private static async Task<string> ValidateImageAsync(
        Stream stream,
        string fileName,
        long fileSize,
        long maxFileSize)
    {
        if (fileSize <= 0 || fileSize > maxFileSize)
        {
            throw new ArgumentException(
                "Each image must be greater than 0 bytes and no larger than 200 KB.");
        }

        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        if (extension is not ".png" and not ".jpg"
            and not ".jpeg" and not ".webp")
        {
            throw new ArgumentException(
                "Only PNG, JPG, JPEG and WebP images are allowed.");
        }

        if (!stream.CanSeek)
        {
            throw new ArgumentException(
                "The uploaded image stream must support seeking.");
        }

        var originalPosition = stream.Position;
        var header = new byte[12];

        try
        {
            stream.Position = 0;

            var bytesRead = await stream.ReadAsync(
                header.AsMemory(0, header.Length));

            bool validSignature = extension switch
            {
                ".png" => bytesRead >= 8 &&
                    header.AsSpan(0, 8).SequenceEqual(
                        new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),

                ".jpg" or ".jpeg" => bytesRead >= 3 &&
                    header[0] == 0xFF &&
                    header[1] == 0xD8 &&
                    header[2] == 0xFF,

                ".webp" => bytesRead >= 12 &&
                    header.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
                    header.AsSpan(8, 4).SequenceEqual("WEBP"u8),

                _ => false
            };

            if (!validSignature)
            {
                throw new ArgumentException(
                    "The file contents do not match the supplied image format.");
            }
        }
        finally
        {
            stream.Position = originalPosition;
        }

        return extension;
    }

}
