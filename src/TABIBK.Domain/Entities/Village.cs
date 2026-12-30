using TABIBK.Domain.Common;

namespace TABIBK.Domain.Entities;

public class Village : BaseEntity
{
    public string NameAr { get; set; } = string.Empty;

    public int DistrictId { get; set; }

    public District District { get; set; } = null!;
}