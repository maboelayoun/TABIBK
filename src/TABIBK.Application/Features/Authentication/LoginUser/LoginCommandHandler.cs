using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Features.Authentication.LoginUser;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Authentication.LoginUser;

public class LoginCommandHandler
    : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<LoginResponse> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository
            .GetByPhoneNumberAsync(request.PhoneNumber);

        if (user is null)
            throw new Exception("Invalid PhoneNumber or password");

        if (!user.IsVerified)
            throw new Exception("Account is not verified");

        if (!user.IsActive)
            throw new Exception("Account is disabled");

        // مؤقتاً
        var isValidPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        if (!isValidPassword)
            throw new Exception("Invalid GetByPhoneNumberAsync or password");

        var token =
            _jwtTokenService.GenerateToken(user);

        return new LoginResponse
        {
            AccessToken = token,
            ExpiresAt = DateTime.Now.AddDays(7),
            FullName = user.FullName
        };
    }
}