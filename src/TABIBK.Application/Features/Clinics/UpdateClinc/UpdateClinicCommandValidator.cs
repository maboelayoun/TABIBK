using FluentValidation;

namespace TABIBK.Application.Features.Clinics.UpdateClinc;

public class UpdateClinicCommandValidator
    : AbstractValidator<UpdateClinicCommand>
{
    public UpdateClinicCommandValidator()
    {
        // Clinic Id
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Clinic id is required.");

        // Clinic Name
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Clinic name is required.")
            .MaximumLength(200)
            .WithMessage("Clinic name cannot exceed 200 characters.");

        // Governorate (Required)
        RuleFor(x => x.GovernorateId)
            .GreaterThan(0)
            .WithMessage("Governorate is required.");

        // District (Optional)
        RuleFor(x => x.DistrictId)
            .GreaterThan(0)
            .When(x => x.DistrictId.HasValue)
            .WithMessage("Invalid district.");

        // Village (Optional)
        RuleFor(x => x.VillageId)
            .GreaterThan(0)
            .When(x => x.VillageId.HasValue)
            .WithMessage("Invalid village.");

        // Village requires District
        RuleFor(x => x.VillageId)
            .Must((request, villageId) =>
                !villageId.HasValue || request.DistrictId.HasValue)
            .WithMessage(
                "District must be selected when village is selected.");

        // Address
        RuleFor(x => x.Address)
            .NotEmpty()
            .WithMessage("Clinic address is required.")
            .MaximumLength(500);

        // Phone Number
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("Phone number is required.")
            .MaximumLength(20)
            .WithMessage("Phone number cannot exceed 20 characters.")
            .Matches(@"^\+?[0-9]{8,15}$")
            .WithMessage("Invalid phone number format.");

        // Consultation Fee
        RuleFor(x => x.ConsultationFee)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Consultation fee cannot be negative.");

        // Patients Per Hour
        RuleFor(x => x.PatientsPerHour)
            .InclusiveBetween(1, 6)
            .WithMessage("Patients per hour must be between 1 and 6.");

        // Latitude
        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90m, 90m)
            .When(x => x.Latitude.HasValue)
            .WithMessage("Latitude must be between -90 and 90.");

        // Longitude
        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180m, 180m)
            .When(x => x.Longitude.HasValue)
            .WithMessage("Longitude must be between -180 and 180.");

        // Location Coordinates
        RuleFor(x => x)
            .Must(x =>
                x.Latitude.HasValue == x.Longitude.HasValue)
            .WithMessage(
                "Latitude and longitude must be provided together.");
    }
}