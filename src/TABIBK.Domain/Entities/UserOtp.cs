using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Common;
using TABIBK.Domain.Enums;

namespace TABIBK.Domain.Entities
{
    public class UserOtp : BaseEntity
    {
        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public string Code { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }

        public bool IsUsed { get; set; }
        public OtpPurpose Purpose { get; set; }
        public int FailedAttempts { get; set; }
        public byte[] RowVersion { get; set; } = [];
    }
}
