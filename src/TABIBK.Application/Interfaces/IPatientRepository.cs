using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TABIBK.Application.Interfaces
{
    public interface IPatientRepository
    {
            Task<List<Patient>> GetAllWithUserAsync();
            Task<Patient?> GetByIdWithUserAsync(int id);    // بتتبّع (Tracking) علشان نعدّل
             Task SaveChangesAsync();
    }
}
