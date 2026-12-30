using MediatR;

namespace TABIBK.Application.Features.Authentication.ChangePassword;

public record ChangePasswordCommand(
    int UserId,
    string CurrentPassword,
    string NewPassword
) : IRequest<bool>;