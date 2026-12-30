using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Bookings.Queries.GetBookingReceipt;

public class GetBookingReceiptQueryHandler
    : IRequestHandler<GetBookingReceiptQuery, BookingReceiptDto?>
{
    private readonly IAppointmentRepository _repository;

    public GetBookingReceiptQueryHandler(
        IAppointmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<BookingReceiptDto?> Handle(
        GetBookingReceiptQuery request,
        CancellationToken cancellationToken)
    {
        var receipt = await _repository.GetBookingReceiptAsync(
            request.AppointmentId,
            request.UserId,
            request.Role,
            cancellationToken);

        if (receipt is null)
            return null;

        // Get capacity through repository result
        // We'll add PatientsPerHour to DTO in next step.
        if (receipt.PatientsPerHour > 0)
        {
            var minutesPerPatient = 60.0 / receipt.PatientsPerHour;

            var startOffset = (int)Math.Round(
                (receipt.QueueNumber - 1) * minutesPerPatient);

            var endOffset = (int)Math.Round(
                receipt.QueueNumber * minutesPerPatient);

            receipt.ExpectedStartTime =
                receipt.StartTime.AddMinutes(startOffset);

            receipt.ExpectedEndTime =
                receipt.StartTime.AddMinutes(endOffset);
        }

        return receipt;
    }
}