
using Serilog;

namespace SCG.AuditoriumBooking.api.Logging;

public sealed class AuditLogger : IDisposable
{
    private readonly Serilog.ILogger _logger;

    public AuditLogger(Serilog.ILogger logger)
    {
        _logger = logger;
    }

    public void Log(
        int? userId,
        string action,
        string status,
        string? description = null)
    {
        _logger
            .ForContext("UserId", userId)
            .ForContext("Action", action)
            .ForContext("Status", status)
            .ForContext("Description", description)
            .Information("Audit event");
    }

    public void Dispose()
    {
        (_logger as IDisposable)?.Dispose();
    }
}
