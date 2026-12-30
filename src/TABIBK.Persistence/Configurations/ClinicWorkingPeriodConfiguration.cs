using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TABIBK.Domain.Entities;

namespace TABIBK.Persistence.Configurations;

public class ClinicWorkingPeriodConfiguration
    : IEntityTypeConfiguration<ClinicWorkingPeriod>
{
    public void Configure(
        EntityTypeBuilder<ClinicWorkingPeriod> builder)
    {
        builder.ToTable("ClinicWorkingPeriods");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DayOfWeek)
            .IsRequired();

        builder.Property(x => x.StartTime)
            .HasColumnType("time")
            .IsRequired();

        builder.Property(x => x.EndTime)
            .HasColumnType("time")
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.HasOne(x => x.Clinic)
            .WithMany(x => x.WorkingPeriods)
            .HasForeignKey(x => x.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.ClinicId,
            x.DayOfWeek
        });
    }
}