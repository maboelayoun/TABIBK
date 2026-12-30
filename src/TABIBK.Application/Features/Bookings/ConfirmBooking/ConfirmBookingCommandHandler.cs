using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Bookings.ConfirmBooking;

public class ConfirmBookingCommandHandler
    : IRequestHandler<ConfirmBookingCommand, ConfirmBookingResultDto>
{
    private readonly IAppointmentRepository _repository;

    public ConfirmBookingCommandHandler(
        IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<ConfirmBookingResultDto> Handle(
        ConfirmBookingCommand request,
        CancellationToken cancellationToken)
    {
        return await _repository.ConfirmBookingAsync(
            request,
            cancellationToken);
    }
}