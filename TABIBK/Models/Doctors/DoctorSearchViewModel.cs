using TABIBK.Models.Common;

namespace TABIBK.Models.Doctors;

public class DoctorSearchViewModel
{
    public string? DoctorName { get; set; }

    public int? SpecialtyId { get; set; }

    public int? GovernorateId { get; set; }

    public int? DistrictId { get; set; }

    public int? VillageId { get; set; }

    public PagedResultDto<DoctorSearchResultDto> Results { get; set; }
        = new();
}