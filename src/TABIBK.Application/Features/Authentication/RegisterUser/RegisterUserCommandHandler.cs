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
    private readonly IEmailTemplateService _emailTemplateService;

    public RegisterUserCommandHandler(
        IUserRepository userRepository,
        IUserOtpRepository userOtpRepository,
        IEmailService emailService,
        IEmailTemplateService emailTemplateService)
    {
        _userRepository = userRepository;
        _userOtpRepository = userOtpRepository;
        _emailService = emailService;
        _emailTemplateService = emailTemplateService;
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

        //if (existingUser is not null)
        //{
        //    throw new BusinessException("رقم الهاتف مسجل بالفعل");
        //}
        //if (existingUserByEmail is not null)
        //{
        //    throw new BusinessException(" البريد الالكتروني مسجل بالفعل");
        //}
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
        var body = _emailTemplateService.GenerateOtpEmail(
           user.FullName,
           otpCode,
           "User Registration Verification",
           10);
        await _emailService.SendAsync(
                user.Email!,
                "Verify Your Email Address - TABIBK",
                body
            );
        #endregion
        return user.Id;
    }
}