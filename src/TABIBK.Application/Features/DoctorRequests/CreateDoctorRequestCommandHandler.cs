using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Features.DoctorRequests.CreateDoctorRequest;

public class CreateDoctorRequestCommandHandler
    : IRequestHandler<CreateDoctorRequestCommand, int>
{
    private readonly IDoctorRequestRepository
        _repository;

    private readonly IEmailService _emailService;
    public CreateDoctorRequestCommandHandler(
        IDoctorRequestRepository repository,
         IEmailService emailService
        )
    {
        _repository = repository;
        _emailService = emailService;
    }

    public async Task<int> Handle(
        CreateDoctorRequestCommand request,
        CancellationToken cancellationToken)
    {
        var otp = new Random().Next(100000, 999999).ToString();
        var doctorRequest =
            new DoctorRequest
            {
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                SpecializationId =
                request.SpecializationId,
                City= request.City,
                YearsOfExperience= request.YearsOfExperience,
                ProfessionalTitle = request.ProfessionalTitle,

                Status =
                    DoctorRequestStatus.Pending,
                OtpCode=otp,
                OtpExpiry = DateTime.Now.AddMinutes(10),
                IsEmailVerified=false,

                LicenseFilePath =
                    request.LicenseFilePath,

                PersonalPhotoPath =
                    request.PersonalPhotoPath
            };

        await _repository.AddAsync(
            doctorRequest);

        await _repository.SaveChangesAsync();
        await _emailService.SendAsync(
    doctorRequest.Email!,
    "Doctor Request Verification",
    $"Your verification code is: {otp}"
);

        return doctorRequest.Id;
    }
}