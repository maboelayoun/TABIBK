using TABIBK.Domain.Entities;
using TABIBK.Models.Common;
using TABIBK.Models.Doctors;

namespace TABIBK.Models;

public record SpecialtyOption(string Id, string Name, string Icon);
public record GovernorateOption(string Id, string Name);
public record CityOption(string Id, string Name, string GovernorateId);

public static class DoctorSearchOptions
{
    public static IReadOnlyList<SpecialtyOption> Specialties { get; } =
    [
        new("dermatology", "الجلدية", "skin"),
        new("internal-medicine", "الباطنة", "stethoscope"),
        new("pediatrics", "الأطفال", "child"),
        new("gynecology", "النساء والتوليد", "female"),
        new("orthopedics", "العظام", "bone"),
        new("ophthalmology", "العيون", "eye"),
        new("dentistry", "الأسنان", "tooth"),
        new("cardiology", "القلب والأوعية الدموية", "heart"),
        new("ent", "الأنف والأذن والحنجرة", "stethoscope"),
        new("neurology", "المخ والأعصاب", "stethoscope"),
        new("physiotherapy", "العلاج الطبيعي", "bone")
    ];

    public static IReadOnlyList<GovernorateOption> Governorates { get; } =
    [
        new("cairo", "القاهرة"),
        new("giza", "الجيزة"),
        new("alexandria", "الإسكندرية")
    ];

    public static IReadOnlyList<CityOption> Cities { get; } =
    [
        new("nasr-city", "مدينة نصر", "cairo"),
        new("maadi", "المعادي", "cairo"),
        new("new-cairo", "القاهرة الجديدة", "cairo"),
        new("dokki", "الدقي", "giza"),
        new("sheikh-zayed", "الشيخ زايد", "giza"),
        new("smouha", "سموحة", "alexandria"),
        new("sidi-gaber", "سيدي جابر", "alexandria")
    ];

    public static IEnumerable<CityOption> CitiesIn(string? governorateId) =>
        Cities.Where(city => governorateId is null || city.GovernorateId == governorateId);
}

public sealed record DoctorSearchLocation(string? Specialty, string? Governorate, string? City)
{
    public static DoctorSearchLocation Featured { get; } = new("dermatology", "cairo", "nasr-city");

    public static DoctorSearchLocation Create(string? specialtyId, string? governorateId, string? cityId)
    {
        var specialty = DoctorSearchOptions.Specialties.FirstOrDefault(option => option.Id == specialtyId);
        var governorate = DoctorSearchOptions.Governorates.FirstOrDefault(option => option.Id == governorateId);
        var city = DoctorSearchOptions.CitiesIn(governorate?.Id).FirstOrDefault(option => option.Id == cityId);
        return new DoctorSearchLocation(specialty?.Id, governorate?.Id ?? city?.GovernorateId, city?.Id);
    }
}

public sealed class HomePageViewModel
{
 
    public DoctorSearchLocation Search { get; init; }
        = DoctorSearchLocation.Featured;

    //public IReadOnlyList<DoctorPreview> Doctors { get; init; }
    //    = DoctorDirectory.Previews;

    //public IReadOnlyList<DoctorDto> Doctors { get; init; }
    //    = new List<DoctorDto>();
    public IReadOnlyList<SpecializationDto> Specializations { get; init; }
     = new List<SpecializationDto>();
    public List<LocationOption> Governorates { get; set; } = new();
    public List<DoctorSearchResultDto> Doctors { get; init; }
    = new();
    public bool DistinctDoctors { get; init; } = false;
    public bool IsSearching { get; init; }

    public int CurrentPage { get; init; } = 1;

    public int PageSize { get; init; } = 6;

    public int TotalCount { get; init; }

    public int TotalPages { get; init; }
}


public class DoctorDto
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal? ConsultationFee { get; set; }

    public string SpecializationName { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public bool IsVerified { get; set; }
}

public sealed record DoctorSearchBar(DoctorSearchLocation Location, string SubmitText);
