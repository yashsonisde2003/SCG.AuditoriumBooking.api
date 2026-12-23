namespace SCG.AuditoriumBooking.Application.Features.Authentication.AuditoriumAdminRequest.DTOs;

public sealed class AuditoriumAdminRequestResponse
{
    public int RequestId { get; set; }

    public string Status { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}

