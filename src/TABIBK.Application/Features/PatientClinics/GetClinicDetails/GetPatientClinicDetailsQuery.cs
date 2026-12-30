using MediatR;

namespace TABIBK.Application.Features.PatientClinics.GetClinicDetails;

public record GetPatientClinicDetailsQuery(int ClinicId)
    : IRequest<PatientClinicDetailsDto?>;