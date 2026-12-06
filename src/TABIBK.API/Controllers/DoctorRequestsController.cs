using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TABIBK.Application.Features.DoctorRequests.ApproveDoctorRequest;
using TABIBK.Application.Features.DoctorRequests.CreateDoctorRequest;
using TABIBK.Application.Features.DoctorRequests.RejectDoctorRequest;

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
        CreateDoctorRequestCommand command)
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
    VerifyDoctorRequestOtpCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result)
            return BadRequest("Invalid OTP");

        return Ok("Email verified successfully");
    }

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

    [HttpPost("{id}/reject")]
    public async Task<IActionResult> Reject(
    int id,
    [FromBody] RejectDoctorRequestCommand command)
    {
        if (id != command.DoctorRequestId)
            return BadRequest();

        var result = await _mediator.Send(command);

        return Ok(result);
    }
}