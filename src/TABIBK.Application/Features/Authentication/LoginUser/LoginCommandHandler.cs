using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Authentication.LoginUser;

public class LoginCommandHandler(AccountService accounts, IJwtTokenService tokens)
    : IRequestHandler<LoginCommand, LoginResponse?>
{
    public async Task<LoginResponse?> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var result = await accounts.LoginWithEmailAsync(request.Email, request.Password, cancellationToken);
        if (result.User is null) return null;

        return new LoginResponse
        {
            AccessToken = tokens.GenerateToken(result.User),
            ExpiresAt = DateTime.Now.AddDays(7)
        };
    }
}
