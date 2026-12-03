using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TABIBK.Domain.Entities;

namespace TABIBK.Persistence.Configurations;

public class UserOtpConfiguration : IEntityTypeConfiguration<UserOtp>
{
    public void Configure(EntityTypeBuilder<UserOtp> builder)
    {
        builder.Property(otp => otp.Code).HasMaxLength(512).IsRequired();
        builder.Property(otp => otp.RowVersion).IsRowVersion();
        builder.HasIndex(otp => new { otp.UserId, otp.CreatedDate });
        builder.HasOne(otp => otp.User).WithMany().HasForeignKey(otp => otp.UserId).OnDelete(DeleteBehavior.NoAction);
    }
}
