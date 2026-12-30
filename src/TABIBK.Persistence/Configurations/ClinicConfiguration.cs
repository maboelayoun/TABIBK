using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TABIBK.Domain.Entities;

namespace TABIBK.Persistence.Configurations;

public class ClinicConfiguration : IEntityTypeConfiguration<Clinic>
{
    public void Configure(EntityTypeBuilder<Clinic> builder)
    {
        // Primary Key
        builder.HasKey(x => x.Id);

        // Clinic Name
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(200);

        // Governorate Relationship (Required)
        builder.HasOne(x => x.Governorate)
            .WithMany()
            .HasForeignKey(x => x.GovernorateId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // District Relationship (Optional)
        builder.HasOne(x => x.District)
            .WithMany()
            .HasForeignKey(x => x.DistrictId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        // Village Relationship (Optional)
        builder.HasOne(x => x.Village)
            .WithMany()
            .HasForeignKey(x => x.VillageId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        // Address
        builder.Property(x => x.Address)
            .IsRequired()
            .HasMaxLength(500);

        // Phone Number
        builder.Property(x => x.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        // Consultation Fee
        builder.Property(x => x.ConsultationFee)
            .HasPrecision(18, 2)
            .IsRequired();

        // Patients Per Hour
        builder.Property(x => x.PatientsPerHour)
            .IsRequired();

        // Location
        builder.Property(x => x.Latitude)
            .HasPrecision(9, 6);

        builder.Property(x => x.Longitude)
            .HasPrecision(9, 6);

        // Clinic Status
        builder.Property(x => x.IsActive)
            .IsRequired();

        // Doctor Relationship
        builder.HasOne(x => x.Doctor)
            .WithMany()
            .HasForeignKey(x => x.DoctorId)
            .OnDelete(DeleteBehavior.NoAction);

        // Database Constraints
        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "CK_Clinics_PatientsPerHour",
                "[PatientsPerHour] BETWEEN 1 AND 6");

            t.HasCheckConstraint(
                "CK_Clinics_ConsultationFee",
                "[ConsultationFee] >= 0");

            t.HasCheckConstraint(
                "CK_Clinics_Latitude",
                "[Latitude] IS NULL OR [Latitude] BETWEEN -90 AND 90");

            t.HasCheckConstraint(
                "CK_Clinics_Longitude",
                "[Longitude] IS NULL OR [Longitude] BETWEEN -180 AND 180");
        });
    }
}