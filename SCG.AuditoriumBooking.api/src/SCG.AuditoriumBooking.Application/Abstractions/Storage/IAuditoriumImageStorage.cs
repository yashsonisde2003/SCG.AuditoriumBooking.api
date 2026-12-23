
namespace SCG.AuditoriumBooking.api.Application.Abstractions.Storage;

public interface IAuditoriumImageStorage
{
    Task<string> SaveAsync(
        Stream imageStream,
        string extension,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        string? relativePath,
        CancellationToken cancellationToken = default);
}
