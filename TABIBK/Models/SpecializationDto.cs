namespace TABIBK.Models;

public class SpecializationDto
{
    public int Id { get; set; }

    public string NameAr { get; set; } = string.Empty;

    public string NameEn { get; set; } = string.Empty;

    public string? IconUrl { get; set; }

    public bool IsActive { get; set; }
}