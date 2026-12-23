using Microsoft.AspNetCore.Http;

namespace SCG.AuditoriumBooking.api.Application.Features.Auditoriums.DTOs;

public class UploadAuditoriumImagesRequest
{
    public IFormFile? Image1 { get; set; }

    public IFormFile? Image2 { get; set; }
}