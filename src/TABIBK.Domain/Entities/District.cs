using TABIBK.Domain.Common;

namespace TABIBK.Domain.Entities;

public class District : BaseEntity
{
    public string NameAr { get; set; } = string.Empty;

    public int GovernorateId { get; set; }

    public Governorate Governorate { get; set; } = null!;

    public ICollection<Village> Villages { get; set; }
        = new List<Village>();
}
