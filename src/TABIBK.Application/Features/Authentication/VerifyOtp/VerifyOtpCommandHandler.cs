using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Authentication.LoginUser;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Authentication.VerifyOtp;

public class VerifyOtpCommandHandler
    : IRequestHandler<VerifyOtpCommand, LoginResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUserOtpRepository _userOtpRepository;
    private readonly IJwtTokenService _tokenService;

    public VerifyOtpCommandHandler(
        IUserRepository userRepository,
        IUserOtpRepository userOtpRepository,
        IJwtTokenService tokenService)
    {
        _userRepository = userRepository;
        _userOtpRepository = userOtpRepository;
        _tokenService = tokenService;
    }

    public async Task<LoginResponse> Handle(
        VerifyOtpCommand request,
        CancellationToken cancellationToken)
    {
        // Logic Here
        var user = await _userRepository.GetByPhoneNumberAsync(request.PhoneNumber);
        if (user is null)
        {
            throw new Exception("User Not Found");
        }
        var otp = await _userOtpRepository.GetLatestOtpAsync(user.Id);
        if (otp is null)
        {
            throw new Exception("OTP Not Found");
        }
        if (otp.IsUsed) {
            throw new Exception("OTP Is Used");
        }
        if (otp.ExpiresAt < DateTime.Now)
        {
            throw new Exception("OTP Expired");
        }
        if(otp.Code != request.Code)
        {
            throw new Exception("OTP In Valid");
        }
        user.IsActive = true;
        user.IsVerified = true;
        otp.IsUsed = true;
        await _userOtpRepository.SaveChangesAsync();
        var token = _tokenService.GenerateToken(user);

        return new LoginResponse
        {
            AccessToken = token,
            FullName = user.FullName,
            ExpiresAt = DateTime.Now.AddHours(2),
            Role = (int)user.Role
        };

    }

  
}