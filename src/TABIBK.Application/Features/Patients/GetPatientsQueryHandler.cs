using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Patients
{
  

    public class GetPatientsQueryHandler : IRequestHandler<GetPatientsQuery, List<PatientDto>>
    {
        private readonly IPatientRepository _repository;
        public GetPatientsQueryHandler(IPatientRepository repository) => _repository = repository;

        public async Task<List<PatientDto>> Handle(GetPatientsQuery request, CancellationToken cancellationToken)
        {
            var patients = await _repository.GetAllWithUserAsync();

            return patients.Select(p => new PatientDto
            {
                Id = p.Id,
                FullName = p.User.FullName,
                PhoneNumber = p.User.PhoneNumber,
                Email = p.User.Email,
                IsActive = p.User.IsActive,
                IsVerified = p.User.IsVerified
            }).ToList();
        }
    }
}
