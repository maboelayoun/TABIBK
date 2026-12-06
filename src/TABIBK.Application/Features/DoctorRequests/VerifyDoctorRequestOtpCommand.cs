using MediatR;

public record VerifyDoctorRequestOtpCommand(
    string PhoneNumber,
    string Otp
) : IRequest<bool>;