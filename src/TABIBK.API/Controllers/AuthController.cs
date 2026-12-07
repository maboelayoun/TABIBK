using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TABIBK.Application.Features.Authentication.LoginUser;
using TABIBK.Application.Features.Authentication.RegisterUser;
using TABIBK.Application.Features.Authentication.VerifyOtp;

namespace TABIBK.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuthController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterUserCommand command)
    {
        var userId = await _mediator.Send(command);

        return Ok(new
        {
            Message = "Verification code sent successfully.",
            UserId = userId
        });
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp(
        VerifyOtpCommand command)
    {
        var result = await _mediator.Send(command);

        return Ok(new
        {
            Success = result,
            Message = "Account verified successfully."
        });
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody]
    LoginCommand command)
    {
        var result =
            await _mediator.Send(command);

        return Ok(result);
    }

    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok("Working");
    }


}