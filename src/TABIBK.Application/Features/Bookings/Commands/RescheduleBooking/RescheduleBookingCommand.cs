using MediatR;
using System;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Features.Bookings.Commands.RescheduleBooking;

public record RescheduleBookingCommand(
    int AppointmentId,
    int UserId,
    UserRole Role,
    DateOnly NewDate,
    TimeOnly NewStartTime,
    TimeOnly NewEndTime
) : IRequest<bool>;