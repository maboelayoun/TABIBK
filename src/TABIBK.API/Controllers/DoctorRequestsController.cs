using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using TABIBK.Application.Features.DoctorRequests.ApproveDoctorRequest;
using TABIBK.Application.Features.DoctorRequests.CreateDoctorRequest;
using TABIBK.Application.Features.DoctorRequests.Queries;
using TABIBK.Application.Features.DoctorRequests.RejectDoctorRequest;
using TABIBK.Domain.Enums;

namespace TABIBK.API.Controllers;

[ApiController]
[Route("api/doctor-requests")]
public class DoctorRequestsController
    : ControllerBase
{
    private readonly IMediator _mediator;

    public DoctorRequestsController(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromForm]CreateDoctorRequestCommand command)
    {
        var id =
            await _mediator.Send(command);

        return Ok(new
        {
            RequestId = id,
            Message =
                "Doctor request submitted successfully."
        });
    }


    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp(
   [FromForm] VerifyDoctorRequestOtpCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result)
            return BadRequest("Invalid OTP");

        return Ok("Email verified successfully");
    }
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPost("{id}/approve")]
    public async Task<IActionResult> Approve(int id)
    {
        var result = await _mediator.Send(
            new ApproveDoctorRequestCommand(id));

        return Ok(new
        {
            Message = "Doctor request approved successfully.",
            DoctorId = result
        });
    }
    [Authorize(Roles = nameof(UserRole.Admin))]
    [HttpPost("{id}/reject")]
    public async Task<IActionResult> Reject(
    int id,
     RejectDoctorRequestCommand command)
    {
        if (id != command.DoctorRequestId)
            return BadRequest();

        var result = await _mediator.Send(command);

        return Ok(result);
    }

    [HttpGet]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<ActionResult<List<DoctorRequestDto>>> GetPending()
    {
        var result = await _mediator.Send(new GetPendingDoctorRequestsQuery());
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<ActionResult<DoctorRequestDto>> GetById(int id)
    {
        var result = await _mediator.Send(new GetDoctorRequestByIdQuery(id));

        return result is null
            ? NotFound(new { message = "الطلب غير موجود" })
            : Ok(result);
    }
}