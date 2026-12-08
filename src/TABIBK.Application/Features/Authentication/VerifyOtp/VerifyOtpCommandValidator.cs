using FluentValidation;

namespace TABIBK.Application.Features.Authentication.VerifyOtp;

public class VerifyOtpCommandValidator
    : AbstractValidator<VerifyOtpCommand>
{
    public VerifyOtpCommandValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty();

        RuleFor(x => x.Code)
            .NotEmpty()
            .Length(6);
    }
}