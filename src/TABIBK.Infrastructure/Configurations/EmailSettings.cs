using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TABIBK.Infrastructure.Configurations
{
    public class EmailSettings
    {
        public string Host { get; set; } = string.Empty;

        public int Port { get; set; } = 587;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string? PickupDirectory { get; set; }
    }
}
