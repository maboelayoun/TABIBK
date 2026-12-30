using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;
using TABIBK.Domain.Enums;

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
        public DbSet<ClinicWorkingPeriod> ClinicWorkingPeriods
    => Set<ClinicWorkingPeriod>();
        public DbSet<Governorate> Governorates { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<Village> Villages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(ApplicationDbContext).Assembly);
            //modelBuilder.Entity<User>().HasData(
            //    new User
            //    {
            //        Id = 1,
            //        FullName = "محمود ابوالعيون",
            //        PhoneNumber = "99999999",
            //        Email = "admin@tabibk.com",

            //        //PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            //        PasswordHash = "$2a$11$FRjMRyGoeiI5h / W62 / HNu.4rmNJI0 / RKPfKnaLnwRWEhqY.jekzwW",

            //        Role = UserRole.Admin,

            //        IsVerified = true,

            //        IsActive = true,

            //        CreatedDate = new DateTime(2026, 1, 1)
            //    });
        }

        

    }
}
