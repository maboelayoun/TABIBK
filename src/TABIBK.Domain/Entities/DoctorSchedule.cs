using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Common;

namespace TABIBK.Domain.Entities
{
    public class DoctorSchedule:BaseEntity
    {

        public int DoctorId { get; set; }

        public Doctor Doctor { get; set; } = null!;

        public int ClinicId { get; set; }

        public Clinic Clinic { get; set; } = null!;

        public DayOfWeek DayOfWeek { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public int SlotDurationMinutes { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
