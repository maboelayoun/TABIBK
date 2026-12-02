using System.Globalization;

namespace TABIBK.Models;

public sealed record DoctorPreview(string Slug, string Name, string Title, string SpecialtyId,
    string Location, int ConsultationFee, string Photo)
{
    public string Fee => ArabicDisplay.Number(ConsultationFee);
}

public sealed record ClinicPreview(string Id, string CityId, string Name, string Address, TimeOnly FirstAppointment, int FirstDayOffset = 0)
{
    public string MapUrl => "https://www.google.com/maps/search/?api=1&query=" + Uri.EscapeDataString(Address);
}

public sealed record DoctorProfile(DoctorPreview Doctor, string ProfileTitle, int YearsOfExperience,
    IReadOnlyList<string> Biography, IReadOnlyList<string> Services, IReadOnlyList<ClinicPreview> Clinics,
    string? SearchSummary = null);

public static class DoctorDirectory
{
    private static readonly ClinicPreview NasrCity = new(
        "nasr-city", "nasr-city", "عيادة مدينة نصر", "شارع عباس العقاد، مدينة نصر، القاهرة", new TimeOnly(17, 0));

    private static readonly ClinicPreview NewCairo = new(
        "new-cairo", "new-cairo", "عيادة القاهرة الجديدة", "التجمع الخامس، القاهرة الجديدة، القاهرة", new TimeOnly(18, 0));

    private static readonly DoctorProfile[] Featured =
    [
        new(
            new("ahmed-mohamed", "د. أحمد محمد", "استشاري الجلدية", "dermatology", "مدينة نصر، القاهرة", 300, "doctor-ahmed.webp"),
            "استشاري الأمراض الجلدية", 15,
            ["استشاري الأمراض الجلدية، متخصص في تشخيص وعلاج أمراض الجلد المختلفة مثل حب الشباب والأكزيما والصدفية.",
             "يقدّم الرعاية الطبية والتجميلية لصحة البشرة والشعر، مع متابعة تناسب حالة كل مريض."],
            ["الأمراض الجلدية", "علاج حب الشباب", "العناية بالشعر"],
            [NasrCity, NewCairo], "متخصص في تشخيص وعلاج أمراض الجلد والشعر والأظافر والعناية بالبشرة."),
        new(
            new("mona-mostafa", "د. منى مصطفى", "استشاري النساء والتوليد", "gynecology", "مدينة نصر، القاهرة", 300, "doctor-mona.webp"),
            "استشاري النساء والتوليد", 12,
            ["استشاري النساء والتوليد، تهتم بصحة المرأة والمتابعة الدورية خلال الحمل.",
             "تقدّم استشارات وفحوصات في العيادة وفق احتياجات كل مريضة."],
            ["أمراض النساء", "متابعة الحمل", "الفحوصات الدورية"],
            [NasrCity]),
        new(
            new("karim-ali", "د. كريم علي", "استشاري العظام", "orthopedics", "مدينة نصر، القاهرة", 300, "doctor-karim.webp"),
            "استشاري جراحة العظام", 14,
            ["استشاري جراحة العظام، متخصص في تقييم مشاكل العظام والمفاصل والإصابات الرياضية.",
             "يقدّم الكشف الطبي والمتابعة في العيادة لمساعدة المرضى على استعادة الحركة."],
            ["العظام والمفاصل", "الإصابات الرياضية", "متابعة الكسور"],
            [NasrCity])
    ];

    public static IReadOnlyList<DoctorPreview> Previews { get; } = Featured.Select(profile => profile.Doctor).ToArray();

    public static IReadOnlyList<DoctorProfile> Profiles { get; } =
    [
        ..Featured,
        Dermatologist("sara-hassan", "د. سارة حسن", "أخصائية الجلدية والتجميل", 350, 10, 16, 1,
            "متخصصة في علاج مشكلات البشرة وحب الشباب والتصبغات وإجراءات التجميل غير الجراحية.", "doctor-sara.webp"),
        Dermatologist("omar-adel", "د. عمر عادل", "استشاري الأمراض الجلدية", 250, 14, 18, 1,
            "متخصص في علاج الأمراض الجلدية المزمنة والحساسية الجلدية والعناية بالبشرة.", "doctor-omar.webp"),
        Dermatologist("dina-samir", "د. دينا سمير", "استشارية الأمراض الجلدية", 400, 13, 15, 2,
            "تقدّم استشارات في الأمراض الجلدية والعناية بصحة البشرة والشعر.", "doctor-dina.webp"),
        Dermatologist("tarek-salem", "د. طارق سالم", "استشاري الأمراض الجلدية", 450, 20, 17, 2,
            "متخصص في متابعة الأمراض الجلدية والحساسية وتشخيص مشكلات الجلد والشعر.", "doctor-tarek.webp"),
        Dermatologist("nour-ibrahim", "د. نور إبراهيم", "أخصائية الجلدية", 275, 8, 16, 3,
            "تقدّم الكشف والمتابعة لمشكلات البشرة والشعر في العيادة.", "doctor-nour.webp"),
        Dermatologist("hany-mansour", "د. هاني منصور", "استشاري الأمراض الجلدية", 500, 16, 18, 3,
            "يهتم بتشخيص الأمراض الجلدية المزمنة ومتابعة العناية بالجلد والأظافر.", "doctor-hany.webp")
    ];

    public static DoctorProfile? Find(string slug) =>
        Profiles.FirstOrDefault(profile => string.Equals(profile.Doctor.Slug, slug, StringComparison.OrdinalIgnoreCase));

    private static DoctorProfile Dermatologist(string slug, string name, string title, int fee, int experience,
        int startHour, int dayOffset, string description, string photo) =>
        new(new DoctorPreview(slug, name, title, "dermatology", "مدينة نصر، القاهرة", fee, photo),
            title, experience, [description], ["الأمراض الجلدية", "العناية بالبشرة"],
            [NasrCity with { FirstAppointment = new TimeOnly(startHour, 0), FirstDayOffset = dayOffset }]);
}

internal static class ArabicDisplay
{
    public static string Number(int value) => Digits(value.ToString(CultureInfo.InvariantCulture));

    public static string Digits(string value) =>
        string.Concat(value.Select(character => char.IsAsciiDigit(character) ? (char)('٠' + character - '0') : character));
}
