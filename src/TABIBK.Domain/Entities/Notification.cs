using TABIBK.Domain.Common;
using TABIBK.Domain.Enums;

namespace TABIBK.Domain.Entities;

public class Notification : BaseEntity
{
    // Recipient
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    // Notification content
    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public NotificationType Type { get; set; }

    // Related appointment
    public int? AppointmentId { get; set; }

    public Appointment? Appointment { get; set; }

    // User who performed the action
    public int? ActorUserId { get; set; }

    public User? ActorUser { get; set; }

    // Read status
    public bool IsRead { get; set; } = false;

    public DateTime? ReadAt { get; set; }
}