using System.Collections.Generic;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;

public interface ISpecializationRepository
{
    Task<List<Specialization>> GetAllAsync();

    Task<Specialization?> GetByIdAsync(int id);

    Task AddAsync(Specialization specialization);
    void Update(Specialization specialization);
    void Delete(Specialization specialization);

    Task<bool> ExistsAsync(string nameAr);


    Task SaveChangesAsync();
}