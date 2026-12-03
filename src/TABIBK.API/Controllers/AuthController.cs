using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Authentication;
using TABIBK.Application.Features.Authentication.LoginUser;
using TABIBK.Application.Features.Authentication.RegisterUser;
using TABIBK.Application.Features.Authentication.VerifyOtp;

namespace TABIBK.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("account")]
public class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return result.Error == AccountError.None
            ? Ok(new { Message = "Verification code sent successfully.", UserId = result.User!.Id })
            : AccountProblem(result.Error);
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp(VerifyOtpCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return result.Error == AccountError.None
            ? Ok(new { Success = true, Message = "Account verified successfully." })
            : AccountProblem(result.Error);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return result is null
            ? Unauthorized(new { Error = AccountError.InvalidCredentials.ToString() })
            : Ok(result);
    }

    private IActionResult AccountProblem(AccountError error) => error switch
    {
        AccountError.PhoneInUse or AccountError.EmailInUse or AccountError.Conflict => Conflict(new { Error = error.ToString() }),
        AccountError.TooManyRequests or AccountError.AttemptsExhausted => StatusCode(429, new { Error = error.ToString() }),
        AccountError.DeliveryUnavailable => StatusCode(503, new { Error = error.ToString() }),
        _ => BadRequest(new { Error = error.ToString() })
    };
}
