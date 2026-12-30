using MediatR;
using TABIBK.Models.Common;

namespace TABIBK.Application.Features.Doctors.SearchDoctors;

public record SearchDoctorsQuery : IRequest<PagedResult<DoctorSearchResultDto>>
{
    public string? DoctorName { get; init; }

    public int? SpecialtyId { get; init; }

    public int? GovernorateId { get; init; }

    public int? DistrictId { get; init; }

    public int? VillageId { get; init; }
    public bool DistinctDoctors { get; init; } = false;
    public int Page { get; init; } = 1;

    public int PageSize { get; init; } = 10;
}