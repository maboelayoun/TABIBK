using MediatR;

namespace TABIBK.Application.Features.Authentication.VerifyOtp;

public record VerifyOtpCommand(
    string Email,
    string Code
) : IRequest<AccountResult>;
