using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Common;
using TABIBK.Domain.Enums;

namespace TABIBK.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Email { get; set; }

        public string PasswordHash { get; set; } = string.Empty;

        public UserRole Role { get; set; }

        public bool IsVerified { get; set; }

        public bool IsActive { get; set; }
        public Doctor? Doctor { get; set; }

        public ICollection<Patient> Patients { get; set; }
            = new List<Patient>();
    }
}
