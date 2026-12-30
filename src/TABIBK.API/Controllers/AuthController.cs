    using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
    using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.API.Models.Requests.Authentication;
using TABIBK.Application.Common.Exceptions;
using TABIBK.Application.Features.Authentication.ChangePassword;
using TABIBK.Application.Features.Authentication.LoginUser;
    using TABIBK.Application.Features.Authentication.RegisterUser;
    using TABIBK.Application.Features.Authentication.VerifyOtp;
    using TABIBK.Domain.Entities;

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
        public async Task<IActionResult> Register(RegisterUserCommand command)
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
            return Ok(result);
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody]
        LoginCommand command)
        {
            var result =
                await _mediator.Send(command);

            return Ok(result);
        }
    [HttpPut("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword(
    [FromBody] ChangePasswordRequest request,
    CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var result = await _mediator.Send(
            new ChangePasswordCommand(
                userId,
                request.CurrentPassword,
                request.NewPassword),
            cancellationToken);

        if (!result)
            return NotFound(new
            {
                message = "المستخدم غير موجود."
            });

        return Ok(new
        {
            message = "تم تغيير كلمة المرور بنجاح."
        });
    }


}