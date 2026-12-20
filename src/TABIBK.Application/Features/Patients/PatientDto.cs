using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TABIBK.Application.Features.Patients
{
    public class PatientDto
    {
        public int Id { get; set; }                    // Patient.Id (مش User.Id)
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public bool IsActive { get; set; }             // من User.IsActive
        public bool IsVerified { get; set; }
    }
}
