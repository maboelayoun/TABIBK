using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TABIBK.Domain.Entities;

namespace TABIBK.Persistence.Configurations;

public class SpecializationConfiguration
    : IEntityTypeConfiguration<Specialization>
{
    public void Configure(
        EntityTypeBuilder<Specialization> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.NameAr)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.NameEn)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.IconUrl)
       .HasMaxLength(500);

        builder.Property(x => x.IsActive)
        .IsRequired();

    }
}