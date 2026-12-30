namespace TABIBK.Domain.Enums;

public enum NotificationType
{
    AppointmentBooked = 1,

    AppointmentCancelledByPatient = 2,

    AppointmentCancelledByDoctor = 3,
    AppointmentCancelledByAdmin = 4,
    AppointmentRescheduled = 5
}