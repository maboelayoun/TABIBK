namespace TABIBK.Application.Features.Clinics.DTOs;

public class ClinicDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int GovernorateId { get; set; }

    public int? DistrictId { get; set; }

    public int? VillageId { get; set; }

    public string Address { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public decimal ConsultationFee { get; set; }

    public int PatientsPerHour { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public bool IsActive { get; set; }
}