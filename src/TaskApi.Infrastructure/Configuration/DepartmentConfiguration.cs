using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskApi.Domain.Entities;
using TaskApi.Infrastructure.Common;

namespace TaskApi.Infrastructure.Configuration;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(x => x.Id).HasMaxLength(EfConstants.Length.Short).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(EfConstants.Length.Normal).IsRequired();
        builder.Property(x => x.Initial).HasMaxLength(EfConstants.Length.Short).IsRequired();

        builder.HasData(SeedData.Departments);
    }
}
