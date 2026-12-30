namespace TABIBK.Models.Common;

// عنصر في قايمة منسدلة (محافظة / مركز / قرية): بيرجع من api/Locations/...
public class LocationOption
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
