using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Models.Common;

namespace TABIBK.Application.Features.Bookings.Queries.GetBookings;

public class GetBookingsQueryHandler
    : IRequestHandler<GetBookingsQuery, PagedResult<BookingListItemDto>>
{
    private readonly IAppointmentRepository _repository;

    public GetBookingsQueryHandler(
        IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<BookingListItemDto>> Handle(
        GetBookingsQuery request,
        CancellationToken cancellationToken)
    {
        return await _repository.GetBookingsAsync(
            request.UserId,
            request.Role,
            request.Page,
            request.PageSize,
            cancellationToken);
    }
}