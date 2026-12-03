using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace TABIBK.Application.Features.Authentication.RegisterUser;

public class RegisterUserCommandHandler(AccountService accounts) : IRequestHandler<RegisterUserCommand, AccountResult>
{
    public Task<AccountResult> Handle(RegisterUserCommand request, CancellationToken cancellationToken) =>
        accounts.RegisterAsync(request.FullName, request.PhoneNumber, request.Password, request.Email,
            cancellationToken);
}
