using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using TABIBK.Application.Interfaces;
using TABIBK.Persistence.Context;
using TABIBK.Persistence.Repositories;
namespace TABIBK.Persistence;
public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection s, IConfiguration c)
    {

        s.AddDbContext<ApplicationDbContext>(options =>
                   options.UseSqlServer(
                       c.GetConnectionString("DefaultConnection")));
        s.AddScoped<IUserRepository,
      UserRepository>();

        s.AddScoped<IUserOtpRepository,
            UserOtpRepository>();

        s.AddScoped<
    ISpecializationRepository,
    SpecializationRepository>();

        s.AddScoped<IDoctorRequestRepository, DoctorRequestRepository>();
        s.AddScoped<IDoctorRepository, DoctorRepository>();
        s.AddScoped<IPatientRepository, PatientRepository>();
        return s;
    }
}