using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

public class VerifyDoctorRequestOtpCommandHandler
    : IRequestHandler<VerifyDoctorRequestOtpCommand, bool>
{
    private readonly IDoctorRequestRepository _repository;

    public VerifyDoctorRequestOtpCommandHandler(
        IDoctorRequestRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(
        VerifyDoctorRequestOtpCommand request,
        CancellationToken cancellationToken)
    {
        var doctorRequest =
            await _repository.GetByPhoneAsync(request.PhoneNumber);

        if (doctorRequest == null)
            return false;

        if (doctorRequest.OtpCode != request.Otp)
            return false;

        if (doctorRequest.OtpExpiry < DateTime.Now)
            return false;

        doctorRequest.IsEmailVerified = true;
        doctorRequest.OtpCode = null;
        doctorRequest.OtpExpiry = null;

        await _repository.SaveChangesAsync();

        return true;
    }
}