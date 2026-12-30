using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Bookings.ConfirmBooking;
using TABIBK.Application.Features.Bookings.Queries.GetBookingReceipt;
using TABIBK.Application.Features.Bookings.Queries.GetBookings;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;
using TABIBK.Models.Common;

namespace TABIBK.Application.Interfaces;

public interface IAppointmentRepository
{
    Task<Appointment?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<List<Appointment>> GetByPatientIdAsync(
        int patientId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Appointment appointment,
        CancellationToken cancellationToken = default);

    Task<ConfirmBookingResultDto> ConfirmBookingAsync(
    ConfirmBookingCommand command,
    CancellationToken cancellationToken = default);
    Task<PagedResult<BookingListItemDto>> GetBookingsAsync(
     int userId,
     UserRole role,
     int page,
     int pageSize,
     CancellationToken cancellationToken = default);

    Task<BookingReceiptDto?> GetBookingReceiptAsync(
    int appointmentId,
    int userId,
    UserRole role,
    CancellationToken cancellationToken = default);
    Task<bool> CancelBookingAsync(
    int appointmentId,
    int userId,
    UserRole role,
    CancellationToken cancellationToken = default);

    Task<bool> RescheduleBookingAsync(
    int appointmentId,
    int userId,
    UserRole role,
    DateOnly newDate,
    TimeOnly newStartTime,
    TimeOnly newEndTime,
    CancellationToken cancellationToken = default);
    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}