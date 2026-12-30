using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.API.Models.Requests.Bookings;
using TABIBK.Application.Features.Bookings.Commands.CancelBooking;
using TABIBK.Application.Features.Bookings.Commands.RescheduleBooking;
using TABIBK.Application.Features.Bookings.ConfirmBooking;
using TABIBK.Application.Features.Bookings.Queries.GetBookingReceipt;
using TABIBK.Application.Features.Bookings.Queries.GetBookings;
using TABIBK.Domain.Enums;

namespace TABIBK.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IMediator _mediator;

    public BookingsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("confirm")]
    [Authorize(Roles = nameof(UserRole.Patient))]
    public async Task<IActionResult> Confirm(
        [FromBody] ConfirmBookingRequest request,
        CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        if (request.DoctorId <= 0 ||
            request.ClinicId <= 0 ||
            request.Date == default ||
            request.EndTime <= request.StartTime)
        {
            return BadRequest("Invalid booking information.");
        }

        var command = new ConfirmBookingCommand
        {
            UserId = userId,
            DoctorId = request.DoctorId,
            ClinicId = request.ClinicId,
            PatientId = request.PatientId,
            BookForSelf = request.BookForSelf,
            Date = request.Date,
            StartTime = request.StartTime,
            EndTime = request.EndTime
        };

        var result = await _mediator.Send(
            command,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("my")]
    [Authorize(Roles = "Patient,Doctor,Admin")]
    public async Task<IActionResult> GetMyBookings(
       int page = 1,
       int pageSize = 10,
       CancellationToken cancellationToken = default)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var roleValue = User.FindFirstValue(ClaimTypes.Role);

        if (!Enum.TryParse<UserRole>(roleValue, true, out var role))
            return Forbid();

        var result = await _mediator.Send(
            new GetBookingsQuery(userId, role, page, pageSize),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:int}/receipt")]
    [Authorize(Roles = "Patient,Doctor,Admin")]
    public async Task<IActionResult> GetReceipt(
    int id,
    CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var roleValue = User.FindFirstValue(ClaimTypes.Role);

        if (!Enum.TryParse<UserRole>(
            roleValue,
            true,
            out var role))
            return Forbid();

        var result = await _mediator.Send(
            new GetBookingReceiptQuery(id, userId, role),
            cancellationToken);

        if (result is null)
            return NotFound(new
            {
                message = "الإيصال غير موجود أو ليس لديك صلاحية لعرضه."
            });

        return Ok(result);
    }
    [HttpPut("{id:int}/cancel")]
    [Authorize(Roles = "Patient,Doctor,Admin")]
    public async Task<IActionResult> Cancel(
    int id,
    CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest(new
            {
                message = "رقم الحجز غير صحيح."
            });

        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var roleValue = User.FindFirstValue(ClaimTypes.Role);

        if (!Enum.TryParse<UserRole>(
            roleValue,
            true,
            out var role))
        {
            return Forbid();
        }

        try
        {
            var cancelled = await _mediator.Send(
                new CancelBookingCommand(
                    id,
                    userId,
                    role),
                cancellationToken);

            if (!cancelled)
                return NotFound(new
                {
                    message = "الحجز غير موجود."
                });

            return Ok(new
            {
                message = "تم إلغاء الحجز بنجاح."
            });
        }
        catch (UnauthorizedAccessException)
        {
            return StatusCode(403, new
            {
                message = "ليس لديك صلاحية لإلغاء هذا الحجز."
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }

    [HttpPut("{id:int}/reschedule")]
    [Authorize(Roles = "Patient,Doctor,Admin")]
    public async Task<IActionResult> Reschedule(
    int id,
    [FromBody] RescheduleBookingRequest request,
    CancellationToken cancellationToken)
    {
        if (id <= 0 ||
            request.NewDate == default ||
            request.NewStartTime >= request.NewEndTime)
        {
            return BadRequest(new
            {
                message = "بيانات الموعد الجديد غير صحيحة."
            });
        }

        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var roleValue = User.FindFirstValue(ClaimTypes.Role);

        if (!Enum.TryParse<UserRole>(
            roleValue,
            true,
            out var role))
            return Forbid();

        try
        {
            var updated = await _mediator.Send(
                new RescheduleBookingCommand(
                    id,
                    userId,
                    role,
                    request.NewDate,
                    request.NewStartTime,
                    request.NewEndTime),
                cancellationToken);

            if (!updated)
            {
                return NotFound(new
                {
                    message = "الحجز غير موجود."
                });
            }

            return Ok(new
            {
                message = "تم تعديل موعد الحجز بنجاح."
            });
        }
        catch (UnauthorizedAccessException)
        {
            return StatusCode(403, new
            {
                message = "ليس لديك صلاحية لتعديل هذا الحجز."
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }
}