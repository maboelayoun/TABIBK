using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Common.Exceptions;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Authentication.ChangePassword;

public class ChangePasswordCommandHandler
    : IRequestHandler<ChangePasswordCommand, bool>
{
    private readonly IUserRepository _userRepository;

    public ChangePasswordCommandHandler(
        IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> Handle(
        ChangePasswordCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.CurrentPassword) ||
            string.IsNullOrWhiteSpace(request.NewPassword))
        {
            throw new BusinessException(
                "يرجى إدخال كلمة المرور الحالية والجديدة.");
        }

        if (request.NewPassword.Length < 8)
        {
            throw new BusinessException(
                "كلمة المرور الجديدة يجب ألا تقل عن 8 أحرف.");
        }

        return await _userRepository.ChangePasswordAsync(
            request.UserId,
            request.CurrentPassword,
            request.NewPassword,
            cancellationToken);
    }
}