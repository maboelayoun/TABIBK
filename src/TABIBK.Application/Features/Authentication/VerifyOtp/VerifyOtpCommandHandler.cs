using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Authentication.VerifyOtp;

public class VerifyOtpCommandHandler
    : IRequestHandler<VerifyOtpCommand, bool>
{
    private readonly IUserRepository _userRepository;
    private readonly IUserOtpRepository _userOtpRepository;

    public VerifyOtpCommandHandler(
        IUserRepository userRepository,
        IUserOtpRepository userOtpRepository)
    {
        _userRepository = userRepository;
        _userOtpRepository = userOtpRepository;
    }

    public async Task<bool> Handle(
        VerifyOtpCommand request,
        CancellationToken cancellationToken)
    {
        // Logic Here

        return true;
    }
}