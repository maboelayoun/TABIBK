using TABIBK.Domain.Common;

namespace TABIBK.Domain.Entities;

public class Clinic : BaseEntity
{
    // Doctor Relationship
    public int DoctorId { get; set; }

    public Doctor Doctor { get; set; } = null!;

    // Clinic Information
    public string Name { get; set; } = string.Empty;

    //public string Governorate { get; set; } = string.Empty;

    //public string City { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public int GovernorateId { get; set; }
    public Governorate Governorate { get; set; } = null!;

    public int? DistrictId { get; set; }
    public District? District { get; set; }

    public int? VillageId { get; set; }
    public Village? Village { get; set; }

    public string PhoneNumber { get; set; } = string.Empty;

    // Consultation Fee
    public decimal ConsultationFee { get; set; }

    // Fixed Number of Patients Per Hour
    public int PatientsPerHour { get; set; }

    // Location
    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    // Status
    public bool IsActive { get; set; } = true;
    public ICollection<ClinicWorkingPeriod> WorkingPeriods
    { get; set; } = new List<ClinicWorkingPeriod>();
}