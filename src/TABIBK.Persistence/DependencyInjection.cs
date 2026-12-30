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
        s.AddScoped<IClinicRepository, ClinicRepository>();

        s.AddScoped<IDoctorRequestRepository, DoctorRequestRepository>();
        s.AddScoped<IDoctorRepository, DoctorRepository>();
        s.AddScoped<IPatientRepository, PatientRepository>();
        s.AddScoped<
    IClinicWorkingPeriodRepository,
    ClinicWorkingPeriodRepository>();
        s.AddScoped<
    IGovernorateRepository,
    GovernorateRepository>();
        s.AddScoped<ICenterRepository, CenterRepository>();
        s.AddScoped<IVillageRepository, VillageRepository>();
        s.AddScoped<
    IAppointmentRepository,
    AppointmentRepository>();
        s.AddScoped<
    INotificationRepository,
    NotificationRepository>();
        s.AddScoped<
    IUserProfileRepository,
    UserProfileRepository>();
        return s;
    }
}