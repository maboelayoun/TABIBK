using System.Text.Json.Serialization;

namespace TABIBK.Models.Notifications;

public class NotificationViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public int Type { get; set; }

    public int? AppointmentId { get; set; }

    public bool IsRead { get; set; }

    public DateTime? ReadAt { get; set; }
}