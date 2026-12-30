namespace TABIBK.Application.Features.Doctors.SearchDoctors;

public class DoctorSearchResultDto
{
    public int DoctorId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public string SpecializationName { get; set; } = string.Empty;

    public int ClinicId { get; set; }

    public string ClinicName { get; set; } = string.Empty;

    public string ClinicAddress { get; set; } = string.Empty;

    public decimal ConsultationFee { get; set; }

    public string GovernorateName { get; set; } = string.Empty;

    public string? DistrictName { get; set; }

    public string? VillageName { get; set; }
}