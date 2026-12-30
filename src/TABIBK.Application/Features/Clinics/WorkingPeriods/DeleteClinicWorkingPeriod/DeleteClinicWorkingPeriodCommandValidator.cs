using FluentValidation;

namespace TABIBK.Application.Features.Clinics.WorkingPeriods.DeleteClinicWorkingPeriod;

public class DeleteClinicWorkingPeriodCommandValidator
    : AbstractValidator<DeleteClinicWorkingPeriodCommand>
{
    public DeleteClinicWorkingPeriodCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Working period Id must be greater than zero.");
    }
}