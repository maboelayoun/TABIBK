using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Common;

namespace TABIBK.Domain.Entities
{
    public class Clinic:BaseEntity
    {

        public int DoctorId { get; set; }

        public Doctor Doctor { get; set; } = null!;

        public string Name { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string Governorate { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
