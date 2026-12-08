using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TABIBK.Application.Features.Authentication.LoginUser
{
    public class LoginResponse
    {
        public string AccessToken { get; set; }=string.Empty;
        public string FullName { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
