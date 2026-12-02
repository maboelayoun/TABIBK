using System.Globalization;

namespace TABIBK.Models;

public sealed record BookingSlot(TimeOnly Time, string Label, string Summary, bool IsAvailable);

public sealed record BookingDay(DateOnly Date, string Weekday, string ShortLabel, string FullLabel,
    IReadOnlyList<BookingSlot> Slots);

internal static class AppointmentPreview
{
    private static readonly CultureInfo Arabic = CultureInfo.GetCultureInfo("ar-EG");
    private static readonly TimeZoneInfo CairoTimeZone = TimeZoneInfo.FindSystemTimeZoneById(
        OperatingSystem.IsWindows() ? "Egypt Standard Time" : "Africa/Cairo");

    public static DateTime CairoNow => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, CairoTimeZone);

    public static IReadOnlyList<BookingDay> GetDays(ClinicPreview clinic, DateTime now)
    {
        var firstDate = DateOnly.FromDateTime(now).AddDays(clinic.FirstDayOffset);
        var days = new List<BookingDay>(3);
        for (var offset = 0; offset < 4 && days.Count < 3; offset++)
        {
            var day = BuildDay(firstDate.AddDays(offset), clinic, days.Count, now);
            if (day.Slots.Any(slot => slot.IsAvailable))
            {
                days.Add(day);
            }
        }
        return days;
    }

    private static BookingDay BuildDay(DateOnly date, ClinicPreview clinic, int dayIndex, DateTime now)
    {
        var slots = Enumerable.Range(0, 9).Select(index =>
        {
            var time = clinic.FirstAppointment.AddMinutes(index * 20);
            var clock = ArabicDisplay.Digits(time.ToString("h:mm", CultureInfo.InvariantCulture));
            var isEvening = time.Hour >= 12;
            var unavailable = index == dayIndex || index == dayIndex + 4 || date.ToDateTime(time) <= now;
            return new BookingSlot(time, $"{clock} {(isEvening ? "م" : "ص")}",
                $"{clock} {(isEvening ? "مساءً" : "صباحاً")}", !unavailable);
        }).ToArray();

        return new BookingDay(date, date.ToString("dddd", Arabic), ArabicDisplay.Digits(date.ToString("d MMMM", Arabic)),
            ArabicDisplay.Digits(date.ToString("dddd، d MMMM yyyy", Arabic)), slots);
    }
}

public sealed class DoctorProfileViewModel(DoctorProfile profile, SpecialtyOption specialty, ClinicPreview clinic)
{
    public DoctorProfile Profile { get; } = profile;
    public DoctorPreview Doctor => Profile.Doctor;
    public SpecialtyOption Specialty { get; } = specialty;
    public ClinicPreview Clinic { get; } = clinic;
    public string Experience => ArabicDisplay.Number(Profile.YearsOfExperience);
    public IReadOnlyList<BookingDay> Days { get; } = AppointmentPreview.GetDays(clinic, AppointmentPreview.CairoNow);
    public BookingSlot DefaultSlot => Days[0].Slots.First(slot => slot.IsAvailable);
}
