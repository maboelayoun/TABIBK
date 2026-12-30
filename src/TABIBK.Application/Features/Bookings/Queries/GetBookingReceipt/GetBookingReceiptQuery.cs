using MediatR;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Features.Bookings.Queries.GetBookingReceipt;

public record GetBookingReceiptQuery(
    int AppointmentId,
    int UserId,
    UserRole Role
) : IRequest<BookingReceiptDto?>;