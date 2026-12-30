using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Bookings.Commands.RescheduleBooking;

public class RescheduleBookingCommandHandler
    : IRequestHandler<RescheduleBookingCommand, bool>
{
    private readonly IAppointmentRepository _repository;

    public RescheduleBookingCommandHandler(
        IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        RescheduleBookingCommand request,
        CancellationToken cancellationToken)
    {
        return await _repository.RescheduleBookingAsync(
            request.AppointmentId,
            request.UserId,
            request.Role,
            request.NewDate,
            request.NewStartTime,
            request.NewEndTime,
            cancellationToken);
    }
}