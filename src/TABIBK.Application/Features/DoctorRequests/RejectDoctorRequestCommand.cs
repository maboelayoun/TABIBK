using MediatR;

namespace TABIBK.Application.Features.DoctorRequests.RejectDoctorRequest;

public record RejectDoctorRequestCommand(
    int DoctorRequestId,
    string Reason
) : IRequest<int>;