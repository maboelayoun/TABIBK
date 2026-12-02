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
    public DoctorSearchLocation Search { get; } = DoctorSearchLocation.Featured;
    public IReadOnlyList<DoctorPreview> Doctors { get; } = DoctorDirectory.Previews;
}

public sealed record DoctorSearchBar(DoctorSearchLocation Location, string SubmitText);
