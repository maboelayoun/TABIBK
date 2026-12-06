using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Common;

namespace TABIBK.Domain.Entities
{
    public class Specialization:BaseEntity
    {
        public string NameAr { get; set; } = string.Empty;

        public string NameEn { get; set; } = string.Empty;
        public string? IconUrl { get; set; }

        public bool IsActive { get; set; } = true;
        public ICollection<Doctor> Doctors { get; set; }
    = new List<Doctor>();
    }
}
