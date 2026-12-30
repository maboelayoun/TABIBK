using FluentValidation;

namespace TABIBK.Application.Features.Clinics.WorkingPeriods.UpdateClinicWorkingPeriod;

public class UpdateClinicWorkingPeriodCommandValidator
    : AbstractValidator<UpdateClinicWorkingPeriodCommand>
{
    public UpdateClinicWorkingPeriodCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0);

        RuleFor(x => x.ClinicId)
            .GreaterThan(0);

        RuleFor(x => x.DayOfWeek)
            .IsInEnum();

        RuleFor(x => x.StartTime)
            .LessThan(x => x.EndTime)
            .WithMessage(
                "Start time must be before end time.");

        RuleFor(x => x)
            .Must(x =>
                x.EndTime > x.StartTime &&
                (x.EndTime - x.StartTime).TotalMinutes % 60 == 0)
            .WithMessage(
                "Working period duration must be in full hours.");
    }
}