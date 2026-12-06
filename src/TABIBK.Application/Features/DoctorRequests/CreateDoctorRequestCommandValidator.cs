using FluentValidation;
using TABIBK.Application.Features.DoctorRequests.CreateDoctorRequest;

public class CreateDoctorRequestCommandValidator
    : AbstractValidator<CreateDoctorRequestCommand>
{
    public CreateDoctorRequestCommandValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty();

        RuleFor(x => x.PhoneNumber)
            .NotEmpty();

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.SpecializationId)
            .GreaterThan(0);

        RuleFor(x => x.City)
            .NotEmpty();

        RuleFor(x => x.ProfessionalTitle)
            .NotEmpty();

        RuleFor(x => x.LicenseFilePath)
            .NotEmpty();

        RuleFor(x => x.PersonalPhotoPath)
            .NotEmpty();
    }
}