using MediatR;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Features.Bookings.Commands.CancelBooking;

public record CancelBookingCommand(
    int AppointmentId,
    int UserId,
    UserRole Role
) : IRequest<bool>;