using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Features.Authentication.LoginUser
{
    public class LoginResponse
    {
        public int UserId { get; set; }
        public string AccessToken { get; set; }=string.Empty;
        public string FullName { get; set; }
        public DateTime ExpiresAt { get; set; }
        public int Role { get; set; }
    }
}
