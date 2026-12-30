using MediatR;
using TABIBK.Domain.Enums;
using TABIBK.Models.Common;

namespace TABIBK.Application.Features.Bookings.Queries.GetBookings;

public record GetBookingsQuery(
    int UserId,
    UserRole Role,
    int Page = 1,
    int PageSize = 10
) : IRequest<PagedResult<BookingListItemDto>>;
