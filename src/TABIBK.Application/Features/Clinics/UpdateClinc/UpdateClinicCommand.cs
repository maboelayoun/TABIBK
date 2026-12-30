using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TABIBK.Application.Features.Clinics.UpdateClinc
{
    public record UpdateClinicCommand(
     int Id,
     string Name,
     int GovernorateId,
     int? DistrictId,
     int? VillageId,
     string Address,
     string PhoneNumber,
     decimal ConsultationFee,
     int PatientsPerHour,
     decimal? Latitude,
     decimal? Longitude,
     bool IsActive
 ) : IRequest<Unit>;
}
