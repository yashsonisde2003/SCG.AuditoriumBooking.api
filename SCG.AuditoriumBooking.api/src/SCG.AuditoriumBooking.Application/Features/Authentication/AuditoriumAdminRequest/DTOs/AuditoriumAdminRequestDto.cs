using System.ComponentModel.DataAnnotations;

namespace SCG.AuditoriumBooking.Application.Features.Authentication.AuditoriumAdminRequest.DTOs;

public sealed class AuditoriumAdminRequestDto
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string AdminName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string ContactNumber { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    [StringLength(100)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Compare(nameof(Password),
        ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string AuditoriumName { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Location { get; set; }

    [Range(1, int.MaxValue)]
    public int? Capacity { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }
}
