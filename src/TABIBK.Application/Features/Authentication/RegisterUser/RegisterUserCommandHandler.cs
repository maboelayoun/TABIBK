using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Common.Exceptions;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Features.Authentication.RegisterUser;

public class RegisterUserCommandHandler
    : IRequestHandler<RegisterUserCommand, int>
{
    private readonly IUserRepository _userRepository;
    private readonly IUserOtpRepository _userOtpRepository;
    private readonly IEmailService _emailService;

    public RegisterUserCommandHandler(
        IUserRepository userRepository,
        IUserOtpRepository userOtpRepository,
        IEmailService emailService)
    {
        _userRepository = userRepository;
        _userOtpRepository = userOtpRepository;
        _emailService = emailService;
    }

    public async Task<int> Handle(
        RegisterUserCommand request,
        CancellationToken cancellationToken)
    {
        var existingUser =
            await _userRepository.GetByPhoneNumberAsync(
                request.PhoneNumber);
        var existingUserByEmail =
           await _userRepository.GetByEmailAsync(
               request.Email);

        if (existingUser is not null)
        {
            throw new BusinessException("رقم الهاتف مسجل بالفعل");
        }
        if (existingUserByEmail is not null)
        {
            throw new BusinessException(" البريد الالكتروني مسجل بالفعل");
        }
        // TODO: Replace with BCrypt later
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User
        {
            FullName = request.FullName,
            PhoneNumber = request.PhoneNumber,
            Email = request.Email,
            PasswordHash = passwordHash,
            Role = UserRole.Patient,
            IsVerified = false,
            IsActive = false
        };

        await _userRepository.AddAsync(user);

        await _userRepository.SaveChangesAsync();

        var otpCode = Random.Shared
            .Next(100000, 999999)
            .ToString();

        var otp = new UserOtp
        {
            UserId = user.Id,
            Code = otpCode,
            ExpiresAt = DateTime.Now.AddMinutes(5),
            IsUsed = false
        };
        DateTime x = DateTime.Now;
        DateTime y = DateTime.Now.AddMinutes(5);
        await _userOtpRepository.AddAsync(otp);

        await _userOtpRepository.SaveChangesAsync();

        //await _emailService.SendAsync(
        //    user.Email!,
        //    "TABIBK Verification Code",
        //    $"""
        //    <h2>Welcome to TABIBK</h2>

        //    <p>Your verification code is:</p>

        //    <h1>{otpCode}</h1>

        //    <p>This code expires in 5 minutes.</p>
        //    """);
        #region Send Email
        await _emailService.SendAsync(
    user.Email!,
    "Verify Your Email Address - TABIBK",
    $@"
<!DOCTYPE html>
<html>
<head>
<meta charset='UTF-8'>
</head>
<body style='margin:0;padding:0;background-color:#f4f7fb;font-family:Arial,sans-serif;'>

<div style='max-width:600px;margin:30px auto;background:#ffffff;border-radius:12px;overflow:hidden;box-shadow:0 2px 10px rgba(0,0,0,0.08);'>

    <div style='background:#0077B6;padding:30px;text-align:center;'>
        <h1 style='color:#ffffff;margin:0;'>TABIBK</h1>
        <p style='color:#eaf6ff;margin-top:10px;'>
            Healthcare Appointment Platform
        </p>
    </div>

    <div style='padding:40px;'>

        <h2 style='color:#333;'>Welcome to TABIBK 👨‍⚕️</h2>

        <p style='color:#555;line-height:1.8;'>
            Thank you for registering with TABIBK.
            To complete your registration, please verify your email address using the code below.
        </p>

        <div style='text-align:center;margin:35px 0;'>

            <div style='display:inline-block;
                        background:#f8fafc;
                        border:2px dashed #0077B6;
                        padding:20px 40px;
                        border-radius:12px;'>

                <span style='font-size:34px;
                             font-weight:bold;
                             letter-spacing:8px;
                             color:#0077B6;'>
                    {otpCode}
                </span>

            </div>

        </div>

        <p style='color:#555;line-height:1.8;'>
            This verification code will expire in
            <strong>5 minutes</strong>.
        </p>

        <p style='color:#555;line-height:1.8;'>
            If you did not request this verification, you can safely ignore this email.
        </p>

    </div>

    <div style='background:#f8f9fa;
                text-align:center;
                padding:20px;
                color:#888;
                font-size:12px;'>

        © TABIBK Healthcare Platform<br/>
        Connecting Patients with Trusted Healthcare Professionals

    </div>

</div>

</body>
</html>"
);
        #endregion
        return user.Id;
    }
}