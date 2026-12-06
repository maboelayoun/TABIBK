using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Features.DoctorRequests.RejectDoctorRequest;

public class RejectDoctorRequestCommandHandler
    : IRequestHandler<RejectDoctorRequestCommand, int>
{
    private readonly IDoctorRequestRepository _doctorRequestRepository;
    private readonly IEmailService _emailService;

    public RejectDoctorRequestCommandHandler(
        IDoctorRequestRepository doctorRequestRepository,
        IEmailService emailService)
    {
        _doctorRequestRepository = doctorRequestRepository;
        _emailService = emailService;
    }

    public async Task<int> Handle(
        RejectDoctorRequestCommand request,
        CancellationToken cancellationToken)
    {
        var doctorRequest = await _doctorRequestRepository
            .GetByIdAsync(request.DoctorRequestId);

        if (doctorRequest == null)
            throw new Exception("Doctor request not found.");

        if (doctorRequest.Status != DoctorRequestStatus.Pending)
            throw new Exception("Doctor request already processed.");

        doctorRequest.Status = DoctorRequestStatus.Rejected;

        await _doctorRequestRepository.SaveChangesAsync();

        //        await _emailService.SendAsync(
        //            doctorRequest.Email!,
        //            "TABIBK Doctor Request Rejected",
        //            $@"
        //Dear {doctorRequest.FullName},

        //Unfortunately, your doctor registration request has been rejected.

        //Reason:
        //{request.Reason}

        //If you believe this was a mistake, please contact support.

        //TABIBK Team
        //");
        await _emailService.SendAsync(
            doctorRequest.Email!,
            "TABIBK Doctor Application Status",
            $@"
<!DOCTYPE html>
<html>
<head>
<meta charset='UTF-8'>
</head>
<body style='margin:0;padding:0;background-color:#f4f7fb;font-family:Arial,sans-serif;'>

<div style='max-width:600px;margin:30px auto;background:#ffffff;border-radius:12px;overflow:hidden;box-shadow:0 2px 10px rgba(0,0,0,0.08);'>

    <div style='background:#dc3545;padding:25px;text-align:center;'>
        <h1 style='margin:0;color:#ffffff;'>TABIBK</h1>
    </div>

    <div style='padding:35px;'>

        <div style='text-align:center;margin-bottom:25px;'>
            <div style='font-size:60px;'>❌</div>
            <h2 style='color:#dc3545;margin:10px 0;'>
                Application Rejected
            </h2>
        </div>

        <p>Dear Dr. <strong>{doctorRequest.FullName}</strong>,</p>

        <p style='line-height:1.8;color:#555;'>
            Thank you for your interest in joining the TABIBK platform.
            After reviewing your application, we regret to inform you that it has not been approved at this time.
        </p>

        <div style='background:#fff3cd;
                    border-left:5px solid #ffc107;
                    padding:15px;
                    margin:25px 0;
                    border-radius:6px;'>

            <strong>Reason for Rejection</strong>

            <p style='margin-top:10px;color:#555;'>
                {request.Reason}
            </p>

        </div>

        <p style='line-height:1.8;color:#555;'>
            If the issue can be corrected, you are welcome to submit a new application with the required updates.
        </p>

        <p style='line-height:1.8;color:#555;'>
            For any questions, please contact our support team.
        </p>

        <p style='margin-top:30px;'>
            Best regards,<br/>
            <strong>TABIBK Team</strong>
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

        return doctorRequest.Id;
    }
}