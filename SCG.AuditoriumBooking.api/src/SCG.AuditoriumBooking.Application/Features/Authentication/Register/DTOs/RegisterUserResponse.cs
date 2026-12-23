namespace SCG.AuditoriumBooking.Application.Features.Authentication.Register.DTOs;

public sealed class RegisterUserResponse
{
    public int UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;
}
