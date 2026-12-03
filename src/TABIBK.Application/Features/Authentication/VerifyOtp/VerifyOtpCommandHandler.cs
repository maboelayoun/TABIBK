using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace TABIBK.Application.Features.Authentication.VerifyOtp;

public class VerifyOtpCommandHandler(AccountService accounts) : IRequestHandler<VerifyOtpCommand, AccountResult>
{
    public Task<AccountResult> Handle(VerifyOtpCommand request, CancellationToken cancellationToken) =>
        accounts.VerifyEmailRegistrationAsync(request.Email, request.Code, cancellationToken);
}
