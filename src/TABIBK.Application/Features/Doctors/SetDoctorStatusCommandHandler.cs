using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Doctors
{
    public class SetDoctorStatusCommandHandler : IRequestHandler<SetDoctorStatusCommand, bool>
    {
        private readonly IDoctorRepository _repository;
        public SetDoctorStatusCommandHandler(IDoctorRepository repository) => _repository = repository;

        public async Task<bool> Handle(SetDoctorStatusCommand request, CancellationToken cancellationToken)
        {
            var doctor = await _repository.GetByIdWithUserAsync(request.Id);
            if (doctor is null) return false;

            doctor.User.IsActive = request.IsActive;
            await _repository.SaveChangesAsync();
            return true;
        }
    }
}
