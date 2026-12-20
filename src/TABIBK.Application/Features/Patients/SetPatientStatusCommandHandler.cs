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
    public class SetPatientStatusCommandHandler : IRequestHandler<SetPatientStatusCommand, bool>
    {
        private readonly IPatientRepository _repository;
        public SetPatientStatusCommandHandler(IPatientRepository repository) => _repository = repository;

        public async Task<bool> Handle(SetPatientStatusCommand request, CancellationToken cancellationToken)
        {
            var patient = await _repository.GetByIdWithUserAsync(request.Id);
            if (patient is null) return false;

            patient.User.IsActive = request.IsActive;
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}
