using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.Clinics.UpdateClinc
{
    public class UpdateClinicCommandHandler
      : IRequestHandler<UpdateClinicCommand, Unit>
    {
        private readonly IClinicRepository _clinicRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly ICurrentUserService _currentUserService;

        public UpdateClinicCommandHandler(
            IClinicRepository clinicRepository,
            IDoctorRepository doctorRepository,
            ICurrentUserService currentUserService)
        {
            _clinicRepository = clinicRepository;
            _doctorRepository = doctorRepository;
            _currentUserService = currentUserService;
        }

        public async Task<Unit> Handle(
            UpdateClinicCommand request,
            CancellationToken cancellationToken)
        {
            // 1. Get logged-in UserId
            var userId = _currentUserService.UserId;

            if (!userId.HasValue)
            {
                throw new UnauthorizedAccessException(
                    "User is not authenticated.");
            }

            // 2. Get Doctor by UserId
            var doctor = await _doctorRepository
                .GetByUserIdAsync(
                    userId.Value,
                    cancellationToken);

            if (doctor is null)
            {
                throw new KeyNotFoundException(
                    "Doctor profile not found.");
            }

            // 3. Get Clinic (tracked، علشان هنعدّل عليه)
            var clinic = await _clinicRepository
                .GetByIdAsync(
                    request.Id,
                    cancellationToken);

            // 4. العيادة لازم تكون موجودة وبتاعة الدكتور الحالي.
            //    بنرجّع "Not found" في الحالتين علشان محدش يعرف إن عيادة دكتور تاني موجودة.
            if (clinic is null || clinic.DoctorId != doctor.Id)
            {
                throw new KeyNotFoundException(
                    "Clinic not found.");
            }

            // 5. Update fields (DoctorId ما بيتغيرش)
            clinic.Name = request.Name;
            clinic.GovernorateId = request.GovernorateId;
            clinic.DistrictId = request.DistrictId;
            clinic.VillageId = request.VillageId;
            clinic.Address = request.Address;
            clinic.PhoneNumber = request.PhoneNumber;

            clinic.ConsultationFee = request.ConsultationFee;
            clinic.PatientsPerHour = request.PatientsPerHour;

            clinic.Latitude = request.Latitude;
            clinic.Longitude = request.Longitude;

            clinic.IsActive = request.IsActive;

            // 6. Mark as updated
            await _clinicRepository.UpdateAsync(
                clinic,
                cancellationToken);

            // 7. Save Changes  (الـ UpdateAsync لوحدها ما بتحفظش)
            await _clinicRepository.SaveChangesAsync(
                cancellationToken);

            return Unit.Value;
        }
    }
}
