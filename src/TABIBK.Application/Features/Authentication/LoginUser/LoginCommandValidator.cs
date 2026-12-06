using FluentValidation;
using TABIBK.Application.Features.Authentication.LoginUser;

namespace TABIBK.Application.Features.Authentication.LoginUser;

public class LoginCommandValidator
    : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty();
    }
}