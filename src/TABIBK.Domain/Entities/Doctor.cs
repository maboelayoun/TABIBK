using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Common;

namespace TABIBK.Domain.Entities
{
    public class Doctor:BaseEntity
    {
        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public int SpecializationId { get; set; }

        public Specialization Specialization { get; set; } = null!;

        public string ProfessionalTitle { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        public decimal ConsultationFee { get; set; }

        public int YearsOfExperience { get; set; }

        public string ProfileImage { get; set; } = string.Empty;

        public string? Bio { get; set; }
    }
}
