using System.ComponentModel.DataAnnotations;

namespace SCG.AuditoriumBooking.Application.Features.Authentication.Login.DTOs
{
    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public string Password { get; set; } = string.Empty;
    }
}