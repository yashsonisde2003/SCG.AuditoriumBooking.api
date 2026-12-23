namespace SCG.AuditoriumBooking.Application.Features.AuditLogs.DTOs;

public sealed class AuditLogResponse
{
    public long AuditLogId { get; set; }

    public int? UserId { get; set; }

    public string UserName { get; set; } = "Anonymous";

    public string Action { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }
}
