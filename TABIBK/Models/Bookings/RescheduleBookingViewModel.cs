using System.ComponentModel.DataAnnotations;

namespace TABIBK.Models.Bookings;

public class RescheduleBookingViewModel
{
    public int AppointmentId { get; set; }

    public int ClinicId { get; set; }

    public string DoctorName { get; set; } = string.Empty;

    public string ClinicName { get; set; } = string.Empty;

    public string PatientName { get; set; } = string.Empty;

    public DateOnly CurrentDate { get; set; }

    public TimeOnly CurrentStartTime { get; set; }

    public TimeOnly CurrentEndTime { get; set; }

    [Required(ErrorMessage = "يرجى اختيار تاريخ جديد.")]
    public DateOnly NewDate { get; set; }

    [Required(ErrorMessage = "يرجى اختيار وقت بداية الموعد.")]
    public TimeOnly NewStartTime { get; set; }

    [Required(ErrorMessage = "يرجى اختيار وقت نهاية الموعد.")]
    public TimeOnly NewEndTime { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}