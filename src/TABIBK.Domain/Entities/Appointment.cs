using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Common;
using TABIBK.Domain.Enums;

namespace TABIBK.Domain.Entities
{
    public class Appointment:BaseEntity
    {
        public int PatientId { get; set; }

        public Patient Patient { get; set; } = null!;

        public int DoctorId { get; set; }

        public Doctor Doctor { get; set; } = null!;

        public int ClinicId { get; set; }

        public Clinic Clinic { get; set; } = null!;

        public int TimeSlotId { get; set; }

        public TimeSlot TimeSlot { get; set; } = null!;
        public int QueueNumber { get; set; }
        public BookingSource BookingSource { get; set; }

        public AppointmentStatus Status { get; set; }

        public string? Notes { get; set; }

        public DateTime BookedAt { get; set; }
    }
}
