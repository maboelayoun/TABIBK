using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TABIBK.Application.Features.Patients
{
    public record SetPatientStatusCommand(int Id, bool IsActive) : IRequest<bool>;
}
