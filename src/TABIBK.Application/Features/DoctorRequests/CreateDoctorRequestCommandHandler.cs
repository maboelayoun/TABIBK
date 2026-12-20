using MediatR;
using Microsoft.AspNetCore.Hosting;
using System;
using System.IO;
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
    private readonly IFileStorageService _fileStorageService;
    private readonly IEmailTemplateService _emailTemplateService;
    public CreateDoctorRequestCommandHandler(
        IDoctorRequestRepository repository,
         IEmailService emailService,
         IEmailTemplateService emailTemplateService,
            IFileStorageService fileStorageService

        )
    {
        _repository = repository;
        _emailService = emailService;
        _fileStorageService = fileStorageService;
        _emailTemplateService = emailTemplateService;
    }

    public async Task<int> Handle(
        CreateDoctorRequestCommand request,
        CancellationToken cancellationToken)
    {
        var otp = new Random().Next(100000, 999999).ToString();

        var PersonalPhotoPath = await _fileStorageService.UploadAsync(
                         request.PersonalPhotoPath.OpenReadStream(),
                         request.PersonalPhotoPath.FileName,
                        "Doctors",
                        cancellationToken);

        var LicenseFilePath = await _fileStorageService.UploadAsync(
                        request.LicenseFilePath.OpenReadStream(),
                        request.LicenseFilePath.FileName,
                       "LicenseFile",
                       cancellationToken);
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
                //role=(int)UserRole.Doctor,

                Status =
                    DoctorRequestStatus.Pending,
                OtpCode=otp,
                OtpExpiry = DateTime.Now.AddMinutes(10),
                IsEmailVerified=false,

                LicenseFilePath =LicenseFilePath,

                PersonalPhotoPath =PersonalPhotoPath
            };

        await _repository.AddAsync(
            doctorRequest);

        await _repository.SaveChangesAsync();
        #region Email body
        //        var body = $@"
        //<!DOCTYPE html>
        //<html>
        //<head>
        //    <meta charset='utf-8'>
        //</head>
        //<body style='margin:0;padding:0;background-color:#f4f7fb;font-family:Arial,sans-serif;'>

        //    <table width='100%' cellpadding='0' cellspacing='0' style='background-color:#f4f7fb;padding:30px 0;'>
        //        <tr>
        //            <td align='center'>

        //                <table width='600' cellpadding='0' cellspacing='0'
        //                       style='background:#ffffff;border-radius:12px;overflow:hidden;'>

        //                    <tr>
        //                        <td align='center'
        //                            style='background:#0077B6;padding:30px;'>

        //                            <h1 style='color:#ffffff;margin:0;'>
        //                                TABIBK
        //                            </h1>

        //                            <p style='color:#eaf6ff;margin-top:10px;'>
        //                                Doctor Registration Verification
        //                            </p>

        //                        </td>
        //                    </tr>

        //                    <tr>
        //                        <td style='padding:40px;'>

        //                            <h2 style='color:#333333;'>
        //                                Welcome Dr. {doctorRequest.FullName}
        //                            </h2>

        //                            <p style='color:#555555;line-height:1.8;'>
        //                                Thank you for applying to join the TABIBK platform.
        //                                To verify your email address and continue your registration,
        //                                please use the verification code below:
        //                            </p>

        //                            <div style='text-align:center;margin:35px 0;'>

        //                                <div style='display:inline-block;
        //                                            background:#f1f5f9;
        //                                            border:2px dashed #0077B6;
        //                                            padding:20px 40px;
        //                                            border-radius:10px;'>

        //                                    <span style='font-size:32px;
        //                                                 letter-spacing:8px;
        //                                                 font-weight:bold;
        //                                                 color:#0077B6;'>
        //                                        {otp}
        //                                    </span>

        //                                </div>

        //                            </div>

        //                            <p style='color:#555555;'>
        //                                This verification code will expire in
        //                                <strong>10 minutes</strong>.
        //                            </p>

        //                            <p style='color:#555555;'>
        //                                If you did not submit this request,
        //                                please ignore this email.
        //                            </p>

        //                        </td>
        //                    </tr>

        //                    <tr>
        //                        <td style='background:#f8fafc;
        //                                   padding:20px;
        //                                   text-align:center;
        //                                   color:#888888;
        //                                   font-size:12px;'>

        //                            © TABIBK Healthcare Platform

        //                        </td>
        //                    </tr>

        //                </table>

        //            </td>
        //        </tr>
        //    </table>

        //</body>
        //</html>";
        var body = _emailTemplateService.GenerateOtpEmail(
            doctorRequest.FullName,
            otp,
            "Doctor Registration Verification",
            10);

        #endregion
        await _emailService.SendAsync(
    doctorRequest.Email!,
    "Verify Your Doctor Registration - TABIBK",
    body);

        return doctorRequest.Id;
    }
}