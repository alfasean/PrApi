using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskApi.Domain.Entities;
using TaskApi.Infrastructure.Common;

namespace TaskApi.Infrastructure.Configuration;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(x => x.Id).HasMaxLength(EfConstants.Length.Normal).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(EfConstants.Length.Normal).IsRequired();

        builder.HasMany(x => x.UsersRoles).WithOne(x => x.Role);

        builder.HasData(SeedData.Roles);
    }
}
