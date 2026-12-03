using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Authentication.VerifyOtp;

public class VerifyOtpCommandHandler
    : IRequestHandler<VerifyOtpCommand, bool>
{
    private readonly IUserRepository _userRepository;
    private readonly IUserOtpRepository _userOtpRepository;

    public VerifyOtpCommandHandler(
        IUserRepository userRepository,
        IUserOtpRepository userOtpRepository)
    {
        _userRepository = userRepository;
        _userOtpRepository = userOtpRepository;
    }

    public async Task<bool> Handle(
        VerifyOtpCommand request,
        CancellationToken cancellationToken)
    {
        // Logic Here
        var user = await _userRepository.GetByEmailAsync(request.Email);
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
        if (otp.ExpiresAt < DateTime.UtcNow)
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

        return true;
    }
}