namespace TABIBK.Application.Features.PatientClinics.GetClinicDetails;

public class PatientClinicDetailsDto
{
    public int ClinicId { get; set; }

    public int DoctorId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string? DoctorImageUrl { get; set; }

    public string SpecializationName { get; set; } = string.Empty;

    public string ClinicName { get; set; } = string.Empty;

    public string ClinicAddress { get; set; } = string.Empty;

    public decimal ConsultationFee { get; set; }

    public string GovernorateName { get; set; } = string.Empty;

    public string? DistrictName { get; set; }

    public string? VillageName { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }
}