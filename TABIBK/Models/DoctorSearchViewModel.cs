using System.Globalization;

namespace TABIBK.Models;

public sealed class DoctorSearchQuery
{
    public string? Specialty { get; set; }
    public string? Governorate { get; set; }
    public string? City { get; set; }
    public int? MinFee { get; set; }
    public int? MaxFee { get; set; }
    public bool Today { get; set; }
    public string? Sort { get; set; }
    public int Page { get; set; } = 1;
}

public sealed record DoctorSearchResult(DoctorProfile Profile, ClinicPreview Clinic, string Location,
    DateTime NextAppointment, string AppointmentLabel);

public sealed class DoctorSearchViewModel
{
    public const int FeeFloor = 200;
    public const int FeeCeiling = 600;
    private const int PageSize = 3;

    public DoctorSearchViewModel(DoctorSearchQuery query)
    {
        Location = DoctorSearchLocation.Create(query.Specialty, query.Governorate, query.City);
        var minFee = Math.Clamp(query.MinFee ?? FeeFloor, FeeFloor, FeeCeiling);
        var maxFee = Math.Clamp(query.MaxFee ?? FeeCeiling, FeeFloor, FeeCeiling);
        MinFee = Math.Min(minFee, maxFee);
        MaxFee = Math.Max(minFee, maxFee);
        TodayOnly = query.Today;
        Sort = query.Sort is "fee-low" or "fee-high" ? query.Sort : "soonest";

        var now = AppointmentPreview.CairoNow;
        var matchingCities = DoctorSearchOptions.CitiesIn(Location.Governorate)
            .Where(city => Location.City is null || city.Id == Location.City).ToDictionary(city => city.Id);

        var matchingDoctors = DoctorDirectory.Profiles.Where(profile =>
            (Location.Specialty is null || profile.Doctor.SpecialtyId == Location.Specialty) &&
            profile.Doctor.ConsultationFee >= MinFee && profile.Doctor.ConsultationFee <= MaxFee);

        var matches = new List<DoctorSearchResult>();
        foreach (var profile in matchingDoctors)
        {
            var next = profile.Clinics.Where(clinic => matchingCities.ContainsKey(clinic.CityId))
                .Select(clinic => MakeResult(profile, clinic, matchingCities[clinic.CityId], now))
                .MinBy(result => result.NextAppointment);
            if (next is not null && (!TodayOnly || next.NextAppointment.Date == now.Date))
            {
                matches.Add(next);
            }
        }

        var sorted = Sort switch
        {
            "fee-low" => matches.OrderBy(result => result.Profile.Doctor.ConsultationFee).ThenBy(result => result.NextAppointment),
            "fee-high" => matches.OrderByDescending(result => result.Profile.Doctor.ConsultationFee).ThenBy(result => result.NextAppointment),
            _ => matches.OrderBy(result => result.NextAppointment)
        };
        TotalPages = Math.Max(1, (matches.Count + PageSize - 1) / PageSize);
        Page = Math.Clamp(query.Page, 1, TotalPages);
        Results = sorted.Skip((Page - 1) * PageSize).Take(PageSize).ToArray();

        var specialtyName = DoctorSearchOptions.Specialties.FirstOrDefault(option => option.Id == Location.Specialty)?.Name;
        var area = DoctorSearchOptions.Cities.FirstOrDefault(option => option.Id == Location.City)?.Name
            ?? DoctorSearchOptions.Governorates.FirstOrDefault(option => option.Id == Location.Governorate)?.Name;
        Heading = (specialtyName, area) switch
        {
            (null, null) => "ابحث عن طبيب",
            (null, _) => $"أطباء في {area}",
            (_, null) => $"أطباء {specialtyName}",
            _ => $"أطباء {specialtyName} في {area}"
        };
    }

    public DoctorSearchLocation Location { get; }
    public int MinFee { get; }
    public int MaxFee { get; }
    public bool TodayOnly { get; }
    public string Sort { get; }
    public int Page { get; }
    public int TotalPages { get; }
    public string Heading { get; }
    public IReadOnlyList<DoctorSearchResult> Results { get; }

    public Dictionary<string, string> RouteValues(int page = 1, bool resetFeesAndAvailability = false)
    {
        var values = new Dictionary<string, string>();
        if (Location.Specialty is not null) values.Add("specialty", Location.Specialty);
        if (Location.Governorate is not null) values.Add("governorate", Location.Governorate);
        if (Location.City is not null) values.Add("city", Location.City);
        if (Sort != "soonest") values.Add("sort", Sort);
        if (page > 1) values.Add("page", page.ToString(CultureInfo.InvariantCulture));
        if (!resetFeesAndAvailability)
        {
            if (MinFee != FeeFloor) values.Add("minFee", MinFee.ToString(CultureInfo.InvariantCulture));
            if (MaxFee != FeeCeiling) values.Add("maxFee", MaxFee.ToString(CultureInfo.InvariantCulture));
            if (TodayOnly) values.Add("today", "true");
        }
        return values;
    }

    private static DoctorSearchResult MakeResult(DoctorProfile profile, ClinicPreview clinic, CityOption city, DateTime now)
    {
        var day = AppointmentPreview.GetDays(clinic, now)[0];
        var slot = day.Slots.First(option => option.IsAvailable);
        var appointment = day.Date.ToDateTime(slot.Time);
        var weekday = (appointment.Date - now.Date).Days switch
        {
            0 => "اليوم",
            1 => "غداً",
            _ => day.ShortLabel
        };
        var governorate = DoctorSearchOptions.Governorates.First(option => option.Id == city.GovernorateId).Name;
        return new DoctorSearchResult(profile, clinic, $"{city.Name}، {governorate}", appointment, $"{weekday} {slot.Label}");
    }
}
