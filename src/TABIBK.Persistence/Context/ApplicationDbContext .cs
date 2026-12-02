using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;

namespace TABIBK.Persistence.Context
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(
       DbContextOptions<ApplicationDbContext> options)
       : base(options)
        {
        }
        public DbSet<User> Users => Set<User>();

        public DbSet<Patient> Patients => Set<Patient>();

        public DbSet<Doctor> Doctors => Set<Doctor>();

        public DbSet<DoctorRequest> DoctorRequests => Set<DoctorRequest>();

        public DbSet<Specialization> Specializations => Set<Specialization>();

        public DbSet<Clinic> Clinics => Set<Clinic>();

        public DbSet<DoctorSchedule> DoctorSchedules => Set<DoctorSchedule>();

        public DbSet<TimeSlot> TimeSlots => Set<TimeSlot>();

        public DbSet<Appointment> Appointments => Set<Appointment>();

        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<UserOtp> UserOtps => Set<UserOtp>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(ApplicationDbContext).Assembly);
        }

    }
}
