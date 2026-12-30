using MediatR;

public record CreateClinicCommand(
    string Name,

    int GovernorateId,
    int? DistrictId,
    int? VillageId,

    string Address,
    string PhoneNumber,
    decimal ConsultationFee,
    int PatientsPerHour,
    decimal? Latitude,
    decimal? Longitude
) : IRequest<int>;