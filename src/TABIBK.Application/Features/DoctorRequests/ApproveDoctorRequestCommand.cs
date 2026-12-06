using MediatR;

namespace TABIBK.Application.Features.DoctorRequests.ApproveDoctorRequest;

public record ApproveDoctorRequestCommand(
    int DoctorRequestId
) : IRequest<int>;