using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskApi.Domain.Entities;
using TaskApi.Infrastructure.Common;

namespace TaskApi.Infrastructure.Configuration;

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.HasKey(c => new { c.UserId, c.RoleId });

        builder.Property(x => x.RoleId).HasMaxLength(EfConstants.Length.Normal).IsRequired();
        builder.Property(x => x.UserId).HasMaxLength(EfConstants.Length.Short).IsRequired();

        builder.HasOne(x => x.Role)
            .WithMany(x => x.UsersRoles)
            .HasForeignKey(x => x.RoleId)
            .HasPrincipalKey(x => x.Id)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.User)
            .WithMany(x => x.UserRoles)
            .HasForeignKey(x => x.UserId)
            .HasPrincipalKey(x => x.Id)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
