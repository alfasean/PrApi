using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskApi.Domain.Entities;
using TaskApi.Infrastructure.Common;

namespace TaskApi.Infrastructure.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(c => c.Id);
        builder.HasIndex(c => c.Email).IsUnique();

        builder.Property(x => x.Id).HasMaxLength(EfConstants.Length.Short).IsRequired();
        builder.Property(x => x.DepartmentId).HasMaxLength(EfConstants.Length.Short).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(EfConstants.Length.Normal).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(EfConstants.Length.Normal).IsRequired();

        builder.HasOne(x => x.Department)
            .WithMany()
            .HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(SeedData.Users);
    }
}
