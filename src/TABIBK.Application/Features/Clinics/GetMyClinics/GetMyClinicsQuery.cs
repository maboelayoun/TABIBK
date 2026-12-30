using MediatR;
using System.Collections.Generic;
using TABIBK.Application.Features.Clinics.DTOs;

namespace TABIBK.Application.Features.Clinics.GetMyClinics;

public record GetMyClinicsQuery()
    : IRequest<List<ClinicDto>>;