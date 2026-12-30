using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Common.Exceptions;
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
            throw new BusinessException("مستخدم غير صالح");

        if (!user.IsVerified)
            throw new BusinessException("الحساب غير مفعل");

        if (!user.IsActive)
            throw new BusinessException("الحساب غير نشط");

        // مؤقتاً
        var isValidPassword = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        if (!isValidPassword)
            throw new BusinessException("رقم الهاتف او الباسورد غير صحيح");

        var token =
            _jwtTokenService.GenerateToken(user);

        return new LoginResponse
        {
            UserId = user.Id,
            AccessToken = token,
            ExpiresAt = DateTime.Now.AddDays(7),
            FullName = user.FullName,
            Role =(int) user.Role
        };
    }
}