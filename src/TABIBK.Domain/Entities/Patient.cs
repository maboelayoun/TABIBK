using TABIBK.Domain.Common;
using TABIBK.Domain.Entities;

public class Patient : BaseEntity
{
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public string FullName { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public string? MobileNumber { get; set; }
    public bool IsAccountOwner { get; set; }
}