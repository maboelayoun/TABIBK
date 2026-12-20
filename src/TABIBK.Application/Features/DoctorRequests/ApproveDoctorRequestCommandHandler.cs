using BCrypt.Net;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Common.Exceptions;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Features.DoctorRequests.ApproveDoctorRequest;

public class ApproveDoctorRequestCommandHandler
    : IRequestHandler<ApproveDoctorRequestCommand, int>
{
    private readonly IDoctorRequestRepository _doctorRequestRepository;
    private readonly IUserRepository _userRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IEmailService _emailService;

    public ApproveDoctorRequestCommandHandler(
        IDoctorRequestRepository doctorRequestRepository,
        IUserRepository userRepository,
        IDoctorRepository doctorRepository,
        IEmailService emailService)
    {
        _doctorRequestRepository = doctorRequestRepository;
        _userRepository = userRepository;
        _doctorRepository = doctorRepository;
        _emailService = emailService;
    }

    public async Task<int> Handle(
        ApproveDoctorRequestCommand request,
        CancellationToken cancellationToken)
    {
        var doctorRequest =
            await _doctorRequestRepository.GetByIdAsync(request.DoctorRequestId);

        if (doctorRequest == null)
            throw new BusinessException("Doctor request not found.");

        if (!doctorRequest.IsEmailVerified)
            throw new BusinessException("Doctor email is not verified.");

        if (doctorRequest.Status != DoctorRequestStatus.Pending)
            throw new BusinessException("Doctor request has already been processed.");

        var existingUser =
            await _userRepository.GetByEmailAsync(doctorRequest.Email!);

        //if (existingUser != null)
        //    throw new BusinessException("A user with this email already exists.");

        // Generate Temporary Password
        var temporaryPassword =
            $"Dr@{Guid.NewGuid().ToString("N")[..8]}";

        // Create User
        var user = new User
        {
            FullName = doctorRequest.FullName,
            Email = doctorRequest.Email!,
            PhoneNumber = doctorRequest.PhoneNumber,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(temporaryPassword),
            Role=UserRole.Doctor,
            IsVerified = true,
            IsActive=true
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        // Create Doctor
        var doctor = new Doctor
        {
            UserId = user.Id,
            SpecializationId = doctorRequest.SpecializationId,
            ProfessionalTitle = doctorRequest.ProfessionalTitle,
            YearsOfExperience = doctorRequest.YearsOfExperience,
            ProfileImage = doctorRequest.PersonalPhotoPath,
            City=doctorRequest.City,
            // Default Values
            ConsultationFee = 0,
            Bio = null
        };

        await _doctorRepository.AddAsync(doctor);
        await _doctorRepository.SaveChangesAsync();

        // Update Request Status
        doctorRequest.Status = DoctorRequestStatus.Approved;

        await _doctorRequestRepository.SaveChangesAsync();

        // Send Credentials
        //        await _emailService.SendAsync(
        //            doctorRequest.Email!,
        //            "TABIBK Doctor Account Approved",
        //            $@"
        //Dear Dr. {doctorRequest.FullName},

        //Congratulations!

        //Your doctor application has been approved.

        //Login Credentials:

        //Email:
        //{doctorRequest.Email}

        //Temporary Password:
        //{temporaryPassword}

        //For security reasons, please change your password after your first login.

        //Best Regards,
        //TABIBK Team"
        //        );
        await _emailService.SendAsync(
           doctorRequest.Email!,
            "TABIBK Doctor Account Approved",
             $@"
<!DOCTYPE html>
<html>
<head>
<meta charset='utf-8'>
</head>
<body style='font-family:Arial,sans-serif;background:#f4f6f9;padding:20px;'>

<div style='max-width:600px;margin:auto;background:#ffffff;border-radius:10px;overflow:hidden;'>

    <div style='background:#28a745;padding:20px;text-align:center;'>
        <h1 style='color:white;margin:0;'>TABIBK</h1>
    </div>

    <div style='padding:30px;'>

        <h2 style='color:#28a745;'>✅ Application Approved</h2>

        <p>Dear Dr. {doctorRequest.FullName},</p>

        <p>
            Congratulations! Your application has been approved and your account has been created successfully.
        </p>

        <div style='background:#f8f9fa;padding:20px;border-radius:8px;border:1px solid #ddd;'>

            <h3>Account Information</h3>

            <p><strong>Email:</strong> {doctorRequest.Email}</p>

            <p><strong>Temporary Password:</strong> {temporaryPassword}</p>

        </div>

        <p style='margin-top:20px;color:#dc3545;'>
            Please change your password after your first login.
        </p>

        <div style='text-align:center;margin-top:30px;'>

            <a href='https://your-tabibk-url.com'
               style='background:#007bff;color:white;padding:12px 25px;
                      text-decoration:none;border-radius:6px;'>
                Login Now
            </a>

        </div>

    </div>

    <div style='background:#f8f9fa;padding:20px;text-align:center;font-size:12px;color:#666;'>

        © TABIBK Healthcare Platform

    </div>

</div>

</body>
</html>"
            );

        return doctor.Id;
    }
}