
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using SCG.AuditoriumBooking.api.Application.Abstractions.Storage;

namespace SCG.AuditoriumBooking.api.Infrastructure.Storage;

public sealed class AuditoriumImageStorage : IAuditoriumImageStorage
{
    private readonly string _storageRoot;


    public AuditoriumImageStorage(
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        var configuredPath =
            configuration["FileStorage:AuditoriumImagesPath"]
            ?? "Uploads/Auditoriums";

        _storageRoot = Path.Combine(
            environment.ContentRootPath,
            configuredPath);

        Directory.CreateDirectory(_storageRoot);
    }


    public async Task<string> SaveAsync(
        Stream imageStream,
        string extension,
        CancellationToken cancellationToken = default)
    {
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(_storageRoot, fileName);

        await using var destination = new FileStream(
            fullPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);

        await imageStream.CopyToAsync(destination, cancellationToken);

        return $"uploads/auditoriums/{fileName}";
    }

    public Task DeleteAsync(
        string? relativePath,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return Task.CompletedTask;

        var fileName = Path.GetFileName(relativePath);

        if (string.IsNullOrWhiteSpace(fileName))
            return Task.CompletedTask;

        var fullPath = Path.Combine(_storageRoot, fileName);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }
}
