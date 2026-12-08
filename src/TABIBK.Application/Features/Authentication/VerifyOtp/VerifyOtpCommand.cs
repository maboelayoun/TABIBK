using MediatR;
using TABIBK.Application.Features.Authentication.LoginUser;

namespace TABIBK.Application.Features.Authentication.VerifyOtp;

public record VerifyOtpCommand(
    string PhoneNumber,
    string Code
) : IRequest<LoginResponse>;