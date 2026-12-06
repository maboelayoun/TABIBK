using MediatR;
using System.Collections.Generic;
using TABIBK.Application.Features.DoctorRequests.Queries;

public record GetPendingDoctorRequestsQuery
    : IRequest<List<DoctorRequestDto>>;