using SCG.AuditoriumBooking.api.Application.Abstractions.Persistence;
using SCG.AuditoriumBooking.api.Application.Features.Bookings.DTOs;
using SCG.AuditoriumBooking.api.Domain.Entities;

namespace SCG.AuditoriumBooking.api.Application.Features.Bookings.Services;

public class BookingService : IBookingService
{
    private const string Pending = "Pending";
    private const string Approved = "Approved";
    private const string Rejected = "Rejected";

    // This must exactly match the RoleName stored in your Users table.
    private const string AuditoriumAdminRole = "AuditoriumAdmin";

    private readonly IBookingRepository _bookingRepository;

    public BookingService(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

  

    public async Task<BookingResponseDto> CreateBookingAsync(
        int userId,
        CreateBookingRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.AuditoriumId <= 0)
            throw new ArgumentException("Invalid auditorium ID.");

        if (string.IsNullOrWhiteSpace(request.EventName))
            throw new ArgumentException("Event name is required.");

        if (string.IsNullOrWhiteSpace(request.Description))
            throw new ArgumentException("Event description is required.");

        if (request.EventName.Length > 200)
            throw new ArgumentException("Event name cannot exceed 200 characters.");

        if (request.Description.Length > 1000)
            throw new ArgumentException("Description cannot exceed 1000 characters.");

        if (request.Attendees.HasValue && request.Attendees.Value <= 0)
            throw new ArgumentException("Attendees must be greater than zero.");

        var result = await _bookingRepository.ExecuteSerializableAsync(
            async ct =>
            {
                // 1. Lock auditorium. All auditorium booking writes use this lock.
                var locked = await _bookingRepository.LockAuditoriumAsync(
                    request.AuditoriumId, ct);

                if (!locked)
                    throw new KeyNotFoundException("Auditorium not found.");

                // 2. Validate auditorium.
                var auditorium = await _bookingRepository.GetAuditoriumAsync(
                    request.AuditoriumId, ct);

                if (auditorium is null || !auditorium.IsActive)
                    throw new InvalidOperationException(
                        "This auditorium is not currently available.");

                // 3. Validate requesting user.
                var user = await _bookingRepository.GetUserAsync(userId, ct);

                if (user is null || !user.IsActive)
                    throw new UnauthorizedAccessException(
                        "Your account is inactive or does not exist.");

                // 4. Validate booking date.
                var today = DateOnly.FromDateTime(DateTime.Today);

                if (request.BookingDate < today)
                    throw new InvalidOperationException(
                        "Past dates cannot be booked.");

                // 5. Check auditorium availability.
                var unavailable =
                    await _bookingRepository.IsDateUnavailableAsync(
                        request.AuditoriumId,
                        request.BookingDate,
                        ct);

                if (unavailable)
                    throw new InvalidOperationException(
                        "The auditorium is unavailable on the selected date.");

                // 6. Check existing approved booking.
                var existingBooking =
                    await _bookingRepository.GetApprovedBookingAsync(
                        request.AuditoriumId,
                        request.BookingDate,
                        ct);

                if (existingBooking is not null)
                    throw new InvalidOperationException(
                        "The auditorium is already booked on the selected date.");

                // 7. Create pending booking.
                var booking = new Booking
                {
                    UserId = userId,
                    AuditoriumId = request.AuditoriumId,

                    BookingDate = request.BookingDate.ToDateTime(
                        TimeOnly.MinValue),

                    // Full-day booking: fixed operating hours.
                    StartTime = new TimeSpan(9, 0, 0),
                    EndTime = new TimeSpan(17, 0, 0),

                    EventName = request.EventName.Trim(),
                    Description = request.Description.Trim(),
                    Attendees = request.Attendees,

                    Status = Pending,

                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = userId
                };

                await _bookingRepository.AddAsync(booking, ct);

                return (
                    Booking: booking,
                    AuditoriumName: auditorium.Name,
                    UserName: user.Name
                );
            },
            cancellationToken);

        // SaveChanges inside the repository has generated BookingId by now.
        return MapToResponse(
            result.Booking,
            result.AuditoriumName,
            result.UserName,
            null);
    }

    public async Task<List<BookingResponseDto>> GetMyBookingsAsync(
    int userId,
    CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid user ID.");

        // Retrieve bookings belonging to the authenticated user.
        var bookings = await _bookingRepository.GetBookingsByUserIdAsync(
            userId,
            cancellationToken);

        var response = new List<BookingResponseDto>();

        foreach (var booking in bookings)
        {
            // Retrieve auditorium details.
            var auditorium = await _bookingRepository.GetAuditoriumAsync(
                booking.AuditoriumId,
                cancellationToken);

            // Retrieve requesting user details.
            var user = await _bookingRepository.GetUserAsync(
                booking.UserId,
                cancellationToken);

            // Retrieve reviewer details if the booking has been approved.
            string? approverName = null;

            if (booking.ApprovedBy.HasValue)
            {
                var approver = await _bookingRepository.GetUserAsync(
                    booking.ApprovedBy.Value,
                    cancellationToken);

                approverName = approver?.Name;
            }

            response.Add(MapToResponse(
                booking,
                auditorium?.Name ?? string.Empty,
                user?.Name ?? string.Empty,
                approverName));
        }

        return response;
    }

    public async Task<List<BookingResponseDto>>
    GetBookingsForAuditoriumAdminAsync(
        int adminId,
        CancellationToken cancellationToken = default)
    {
        if (adminId <= 0)
            throw new ArgumentException("Invalid admin ID.");

        var bookings =
            await _bookingRepository.GetBookingsByAuditoriumAdminIdAsync(
                adminId,
                cancellationToken);

        return bookings.Select(booking =>
            MapToResponse(
                booking,
                booking.Auditorium?.Name ?? string.Empty,
                booking.User?.Name ?? string.Empty,
                booking.Approver?.Name
            )).ToList();
    }

    public async Task<BookingResponseDto> ReviewBookingAsync(
        int reviewerId,
        int bookingId,
        ReviewBookingRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (bookingId <= 0)
            throw new ArgumentException("Invalid booking ID.");

        if (!request.IsApproved &&
            request.RejectionReason?.Length > 1000)
        {
            throw new ArgumentException(
                "Rejection reason cannot exceed 1000 characters.");
        }

        // Read auditorium ID first so we know which row to lock.
        // This is a read-only lookup; the booking is reloaded after locking.
        var auditoriumId =
            await _bookingRepository.GetBookingAuditoriumIdAsync(
                bookingId, cancellationToken);

        if (auditoriumId is null)
            throw new KeyNotFoundException("Booking not found.");

        var result = await _bookingRepository.ExecuteSerializableAsync(
            async ct =>
            {
                // 1. Acquire the auditorium lock.
                var locked = await _bookingRepository.LockAuditoriumAsync(
                    auditoriumId.Value, ct);

                if (!locked)
                    throw new KeyNotFoundException("Auditorium not found.");

                // 2. Reload booking inside the transaction.
                var booking = await _bookingRepository.GetByIdAsync(
                    bookingId, ct);

                if (booking is null)
                    throw new KeyNotFoundException("Booking not found.");

                // 3. Validate auditorium.
                var auditorium = await _bookingRepository.GetAuditoriumAsync(
                    booking.AuditoriumId, ct);

                if (auditorium is null)
                    throw new KeyNotFoundException("Auditorium not found.");

                // 4. Validate reviewer.
                var reviewer = await _bookingRepository.GetUserAsync(
                    reviewerId, ct);

                if (reviewer is null ||
                    !reviewer.IsActive ||
                    reviewer.RoleName != AuditoriumAdminRole)
                {
                    throw new UnauthorizedAccessException(
                        "Only an active Auditorium Admin can review bookings.");
                }

                // 5. Ensure the reviewer owns this auditorium.
                if (auditorium.AdminId != reviewerId)
                    throw new UnauthorizedAccessException(
                        "You cannot manage bookings for this auditorium.");

                // 6. Only pending requests can be reviewed.
                if (booking.Status != Pending)
                    throw new InvalidOperationException(
                        "This booking has already been reviewed.");

                var now = DateTime.UtcNow;

                if (request.IsApproved)
                {
                    if (!auditorium.IsActive)
                        throw new InvalidOperationException(
                            "Bookings cannot be approved for an inactive auditorium.");

                    var bookingDate = DateOnly.FromDateTime(
                        booking.BookingDate);

                    // 7. Ensure date has not been blocked.
                    var unavailable =
                        await _bookingRepository.IsDateUnavailableAsync(
                            booking.AuditoriumId,
                            bookingDate,
                            ct);

                    if (unavailable)
                        throw new InvalidOperationException(
                            "This date has been marked unavailable.");

                    // 8. Ensure another booking has not already been approved.
                    var existingApproved =
                        await _bookingRepository.GetApprovedBookingAsync(
                            booking.AuditoriumId,
                            bookingDate,
                            ct);

                    if (existingApproved is not null)
                        throw new InvalidOperationException(
                            "Another booking has already been approved for this date.");

                    booking.Status = Approved;
                    booking.ApprovedAt = now;
                    booking.ApprovedBy = reviewerId;
                    booking.RejectionReason = null;
                }
                else
                {
                    booking.Status = Rejected;
                    booking.ApprovedAt = null;
                    booking.ApprovedBy = null;

                    // Rejection reason is optional.
                    booking.RejectionReason =
                        string.IsNullOrWhiteSpace(request.RejectionReason)
                            ? null
                            : request.RejectionReason.Trim();
                }

                booking.ModifiedAt = now;
                booking.ModifiedBy = reviewerId;

                return (
                    Booking: booking,
                    AuditoriumName: auditorium.Name,
                    UserName: booking.User?.Name ?? string.Empty,
                    ReviewerName: reviewer.Name
                );
            },
            cancellationToken);

        return MapToResponse(
            result.Booking,
            result.AuditoriumName,
            result.UserName,
            result.ReviewerName);
    }

    public async Task<PagedBookingResponseDto> GetAllBookingsAsync(
    AllBookingsQueryDto query,
    CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        // Validate date range.
        if (query.FromDate.HasValue &&
            query.ToDate.HasValue &&
            query.FromDate.Value > query.ToDate.Value)
        {
            throw new ArgumentException(
                "From date cannot be later than To date.");
        }

        // Validate status.
        if (!string.IsNullOrWhiteSpace(query.Status) &&
            !new[] { Pending, Approved, Rejected, "All" }
                .Contains(query.Status, StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Invalid booking status.");
        }

        // Validate auditorium ID.
        if (query.AuditoriumId.HasValue &&
            query.AuditoriumId.Value <= 0)
        {
            throw new ArgumentException("Invalid auditorium ID.");
        }

        // Validate search length.
        if (query.Search?.Length > 200)
        {
            throw new ArgumentException(
                "Search text cannot exceed 200 characters.");
        }

        // Restrict supported sorting fields.
        var allowedSortFields = new[]
        {
        "BookingDate",
        "CreatedAt",
        "Status",
        "Auditorium"
    };

        if (!allowedSortFields.Contains(
            query.SortBy,
            StringComparer.OrdinalIgnoreCase))
        {
            query.SortBy = "BookingDate";
        }

        if (!string.Equals(
            query.SortOrder,
            "Ascending",
            StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(
            query.SortOrder,
            "Descending",
            StringComparison.OrdinalIgnoreCase))
        {
            query.SortOrder = "Descending";
        }

        // Normalize pagination.
        query.Page = Math.Max(1, query.Page);
        query.PageSize = Math.Clamp(query.PageSize, 1, 100);

        var result = await _bookingRepository.GetAllBookingsAsync(
            query,
            cancellationToken);

        var responseItems = result.Items
            .Select(booking => MapToResponse(
                booking,
                booking.Auditorium?.Name ?? string.Empty,
                booking.User?.Name ?? string.Empty,
                booking.Approver?.Name))
            .ToList();

        return new PagedBookingResponseDto
        {
            Items = responseItems,
            TotalCount = result.TotalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }


    private static BookingResponseDto MapToResponse(
        Booking booking,
        string auditoriumName,
        string userName,
        string? approverName)
    {
        return new BookingResponseDto
        {
            BookingId = booking.BookingId,
            AuditoriumId = booking.AuditoriumId,
            AuditoriumName = auditoriumName,
            UserId = booking.UserId,
            UserName = userName,

            BookingDate = DateOnly.FromDateTime(
                booking.BookingDate),

            StartTime = booking.StartTime,
            EndTime = booking.EndTime,

            EventName = booking.EventName,
            Description = booking.Description,
            Attendees = booking.Attendees,
            Status = booking.Status,

            CreatedAt = booking.CreatedAt,
            ApprovedAt = booking.ApprovedAt,
            ApproverName = approverName,
            RejectionReason = booking.RejectionReason
        };

    }

}