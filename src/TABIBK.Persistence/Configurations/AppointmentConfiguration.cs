using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TABIBK.Domain.Entities;

namespace TABIBK.Persistence.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Patient)
            .WithMany()
            .HasForeignKey(x => x.PatientId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Doctor)
            .WithMany()
            .HasForeignKey(x => x.DoctorId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.Clinic)
            .WithMany()
            .HasForeignKey(x => x.ClinicId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(x => x.TimeSlot)
            .WithMany()
            .HasForeignKey(x => x.TimeSlotId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(x => x.TimeSlotId);
        builder.HasIndex(x => new
        {
            x.TimeSlotId,
            x.QueueNumber
        })
.IsUnique()
.HasFilter("[QueueNumber] IS NOT NULL AND [Status] <> 3");

        builder.ToTable(t =>
    t.HasCheckConstraint(
        "CK_Appointments_QueueNumber",
        "[QueueNumber] IS NULL OR [QueueNumber] > 0"));
    }
}