using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Common.Exceptions;
using TABIBK.Application.Interfaces;

namespace TABIBK.Application.Features.DoctorRequests.Queries
{
    public class GetDoctorRequestByIdQueryHandler
        : IRequestHandler<GetDoctorRequestByIdQuery, DoctorRequestDto?>
    {
        private readonly IDoctorRequestRepository _repository;

        public GetDoctorRequestByIdQueryHandler(IDoctorRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<DoctorRequestDto?> Handle(
            GetDoctorRequestByIdQuery request,
            CancellationToken cancellationToken)
        {
            var entity = await _repository.GetByIdWithSpecializationAsync(request.Id);
            if (entity == null)
            {
                throw new BusinessException("بيانات الدكتور غير متاحة");
            }

            // لو مش موجود نرجّع null، والـ Controller يحوله لـ 404
            return entity?.ToDto();
        }
    }
}
