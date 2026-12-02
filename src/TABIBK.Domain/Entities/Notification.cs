using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Common;

namespace TABIBK.Domain.Entities
{
    public class Notification:BaseEntity
    {
        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; }
    }
}
