using MediatR;
using System.Collections.Generic;

namespace TABIBK.Application.Features.Patients.GetMyPatients;

public record GetMyPatientsQuery(int UserId)
    : IRequest<List<MyPatientDto>>;
