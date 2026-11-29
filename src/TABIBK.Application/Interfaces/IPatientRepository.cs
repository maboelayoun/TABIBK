using System;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;
namespace TABIBK.Application.Interfaces;
public interface IPatientRepository {
    Task<Patient?> GetByIdAsync(Guid id);
}