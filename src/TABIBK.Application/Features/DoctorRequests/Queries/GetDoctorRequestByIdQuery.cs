using MediatR;
using TABIBK.Application.Features.DoctorRequests.Queries;

public record GetDoctorRequestByIdQuery(int Id)
    : IRequest<DoctorRequestDto>;