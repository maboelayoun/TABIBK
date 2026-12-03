using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TABIBK.Domain.Entities;

namespace TABIBK.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(user => user.NormalizedPhoneNumber).HasMaxLength(15);
        builder.HasIndex(user => user.NormalizedPhoneNumber).IsUnique();
        builder.Property(user => user.NormalizedEmail).HasMaxLength(254).UseCollation("Latin1_General_100_BIN2");
        builder.HasIndex(user => user.NormalizedEmail).IsUnique();
        builder.Property(user => user.RowVersion).IsRowVersion();
    }
}
