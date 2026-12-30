using MediatR;
using System;

namespace TABIBK.Application.Features.Bookings.ConfirmBooking;

public record ConfirmBookingCommand : IRequest<ConfirmBookingResultDto>
{
    public int UserId { get; init; }

    public int? PatientId { get; init; }

    public bool BookForSelf { get; init; }

    public int DoctorId { get; init; }

    public int ClinicId { get; init; }

    public DateOnly Date { get; init; }

    public TimeOnly StartTime { get; init; }

    public TimeOnly EndTime { get; init; }
}