using FluentValidation;
using TABIBK.Application.Features.Specializations.UpdateSpecialization;

public class UpdateSpecializationCommandValidator
    : AbstractValidator<UpdateSpecializationCommand>
{
    public UpdateSpecializationCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.NameAr)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.NameEn)
            .NotEmpty()
            .MaximumLength(150);
    }
}