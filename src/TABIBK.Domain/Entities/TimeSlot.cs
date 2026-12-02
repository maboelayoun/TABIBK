using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Common;
using TABIBK.Domain.Enums;

namespace TABIBK.Domain.Entities
{
    public class TimeSlot : BaseEntity
    {
        public int DoctorId { get; set; }

        public Doctor Doctor { get; set; } = null!;

        public int ClinicId { get; set; }

        public Clinic Clinic { get; set; } = null!;

        public DateOnly SlotDate { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public TimeSlotStatus Status
        {
            get; set;
        }
    }
}
