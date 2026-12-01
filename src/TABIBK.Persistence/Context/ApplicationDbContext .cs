using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TABIBK.Domain.Entities;

namespace TABIBK.Persistence.Context
{
    internal class ApplicationDbContext:DbContext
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

    }
}
