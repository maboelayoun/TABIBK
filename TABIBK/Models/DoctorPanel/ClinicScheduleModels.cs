namespace TABIBK.Models.DoctorPanel;

// فترة عمل مضافة (للعرض). الأوقات نص بصيغة "HH:mm:ss" زي ما بترجع من الـ API
public class WorkingPeriodItem
{
    public int Id { get; set; }
    public int DayOfWeek { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
}

// موديل الصفحة
public class ClinicScheduleViewModel
{
    public int ClinicId { get; set; }
    public string ClinicName { get; set; } = string.Empty;
    public int PatientsPerHour { get; set; } = 1;
    public List<WorkingPeriodItem> Periods { get; set; } = new();
}

// اللي بيرجع من الفورم عند الإضافة
public class AddWorkingPeriodForm
{
    public int ClinicId { get; set; }
    public List<int> Days { get; set; } = new();          // Days=6&Days=0&...
    public string StartTime { get; set; } = string.Empty;  // "09:00"
    public string EndTime { get; set; } = string.Empty;    // "13:00"
}
