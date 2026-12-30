using MediatR;
using System.Threading;
using System.Threading.Tasks;
using TABIBK.Application.Interfaces;
using TABIBK.Domain.Entities;

namespace TABIBK.Application.Features.Patients.AddMyPatient;

public class AddMyPatientCommandHandler
    : IRequestHandler<AddMyPatientCommand, int>
{
    private readonly IPatientRepository _repository;

    public AddMyPatientCommandHandler(
        IPatientRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(
        AddMyPatientCommand request,
        CancellationToken cancellationToken)
    {
        var patient = new Patient
        {
            UserId = request.UserId,
            FullName = request.FullName.Trim(),
            DateOfBirth = request.DateOfBirth,
            Gender = request.Gender,
            MobileNumber = request.MobileNumber,
            IsAccountOwner = false
        };

        await _repository.AddAsync(
            patient,
            cancellationToken);

        await _repository.SaveChangesAsync();

        return patient.Id;
    }
}