using TABIBK.Domain.Common;

namespace TABIBK.Domain.Entities;

public class Governorate : BaseEntity
{
    public string NameAr { get; set; } = string.Empty;

    public ICollection<District> Districts { get; set; }
        = new List<District>();
}