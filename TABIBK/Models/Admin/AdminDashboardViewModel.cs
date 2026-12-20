using TABIBK.Models.DoctorRequests;

namespace TABIBK.Models.Admin;

public class AdminDashboardViewModel
{
    public string AdminName { get; set; } = string.Empty;

    // البطاقات الأربعة
    public int PendingDoctorRequests { get; set; }
    public int ActiveDoctors { get; set; }
    public int RegisteredPatients { get; set; }
    public int TotalBookings { get; set; }

    public List<DoctorRequestItem> DoctorRequests { get; set; } = new();
    public List<BookingRow> LatestBookings { get; set; } = new();
}

public class DoctorRequestRow
{
    public int Id { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string RequestDate { get; set; } = string.Empty;
    public string Status { get; set; } = "قيد المراجعة";
}

public class BookingRow
{
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    // Confirmed | Pending | Completed
    public string Status { get; set; } = "Pending";
}
