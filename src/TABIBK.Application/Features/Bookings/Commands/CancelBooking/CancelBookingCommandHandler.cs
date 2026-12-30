using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Bookings.Commands.CancelBooking;

public class CancelBookingCommandHandler
    : IRequestHandler<CancelBookingCommand, bool>
{
    private readonly IAppointmentRepository _repository;

    public CancelBookingCommandHandler(
        IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        CancelBookingCommand request,
        CancellationToken cancellationToken)
    {
        return await _repository.CancelBookingAsync(
            request.AppointmentId,
            request.UserId,
            request.Role,
            cancellationToken);
    }
}