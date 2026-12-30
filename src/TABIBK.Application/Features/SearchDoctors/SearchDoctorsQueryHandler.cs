using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Models.Common;

namespace TABIBK.Application.Features.Doctors.SearchDoctors
{
    public class SearchDoctorsQueryHandler
        : IRequestHandler<
            SearchDoctorsQuery,
            PagedResult<DoctorSearchResultDto>>
    {
        private readonly IDoctorRepository _doctorRepository;

        public SearchDoctorsQueryHandler(
            IDoctorRepository doctorRepository)
        {
            _doctorRepository = doctorRepository;
        }

        public async Task<PagedResult<DoctorSearchResultDto>> Handle(
            SearchDoctorsQuery request,
            CancellationToken cancellationToken)
        {
            return await _doctorRepository.SearchAsync(
                request,
                cancellationToken);
        }
    }
}