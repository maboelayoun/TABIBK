using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TABIBK.Application.Features.Authentication.LoginUser;

    public record LoginCommand(
        string PhoneNumber,
        string Password
    ) : IRequest<LoginResponse>;

