using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Enums;

namespace TABIBK.Application.Features.Doctors
{
    public class GetDoctorsQueryHandler : IRequestHandler<GetDoctorsQuery, List<DoctorDto>>
    {
        private readonly IDoctorRepository _repository;
        public GetDoctorsQueryHandler(IDoctorRepository repository) => _repository = repository;

        public async Task<List<DoctorDto>> Handle(GetDoctorsQuery request, CancellationToken cancellationToken)
        {
            var doctors = await _repository.GetAllWithDetailsAsync();

            return doctors.Select(d => new DoctorDto
            {
                Id = d.Id,
                FullName = d.User.FullName,
                PhoneNumber = d.User.PhoneNumber,
                Email = d.User.Email,
                ConsultationFee = d.ConsultationFee,
                ImageUrl = d.ProfileImage,
                SpecializationName = d.Specialization?.NameAr,
                City = d.City,
                IsActive = d.User.IsActive,
                IsVerified = d.User.IsVerified
            }).ToList();
        }
    }
}
