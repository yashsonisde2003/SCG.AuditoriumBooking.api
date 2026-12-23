using SCG.AuditoriumBooking.api.Application.Features.Bookings.DTOs;

namespace SCG.AuditoriumBooking.api.Application.Features.Bookings.Services;

public interface IBookingService
{
    Task<BookingResponseDto> CreateBookingAsync(
        int userId,
        CreateBookingRequestDto request,
        CancellationToken cancellationToken = default);

    Task<BookingResponseDto> ReviewBookingAsync(
        int reviewerId,
        int bookingId,
        ReviewBookingRequestDto request,
        CancellationToken cancellationToken = default);

 Task<List<BookingResponseDto>> GetMyBookingsAsync(
  int userId,
  CancellationToken cancellationToken = default);

    Task<List<BookingResponseDto>> GetBookingsForAuditoriumAdminAsync(
    int adminId,
    CancellationToken cancellationToken = default);

    Task<PagedBookingResponseDto> GetAllBookingsAsync(
    AllBookingsQueryDto query,
    CancellationToken cancellationToken = default);
}