using MediatR;
using System.Collections.Generic;
using TABIBK.Application.Features.Clinics.WorkingPeriods.DTOs;

namespace TABIBK.Application.Features.Clinics.WorkingPeriods.GetClinicWorkingPeriods;

public record GetClinicWorkingPeriodsQuery(int ClinicId)
    : IRequest<List<ClinicWorkingPeriodDto>>;