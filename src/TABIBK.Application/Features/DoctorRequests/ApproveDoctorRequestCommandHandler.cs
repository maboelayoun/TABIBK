using BCrypt.Net;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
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
            throw new Exception("Doctor request not found.");

        if (!doctorRequest.IsEmailVerified)
            throw new Exception("Doctor email is not verified.");

        if (doctorRequest.Status != DoctorRequestStatus.Pending)
            throw new Exception("Doctor request has already been processed.");

        var existingUser =
            await _userRepository.GetByEmailAsync(doctorRequest.Email!);

        if (existingUser != null)
            throw new Exception("A user with this email already exists.");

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
        await _emailService.SendAsync(
            doctorRequest.Email!,
            "TABIBK Doctor Account Approved",
            $@"
Dear Dr. {doctorRequest.FullName},

Congratulations!

Your doctor application has been approved.

Login Credentials:

Email:
{doctorRequest.Email}

Temporary Password:
{temporaryPassword}

For security reasons, please change your password after your first login.

Best Regards,
TABIBK Team"
        );

        return doctor.Id;
    }
}