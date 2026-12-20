using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TABIBK.Application.Features.Doctors
{
    public record GetDoctorsQuery : IRequest<List<DoctorDto>>;
}
