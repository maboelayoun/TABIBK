using MediatR;

namespace TABIBK.Application.Features.Authentication.VerifyOtp;

public record VerifyOtpCommand(
    string PhoneNumber,
    string Code
) : IRequest<bool>;