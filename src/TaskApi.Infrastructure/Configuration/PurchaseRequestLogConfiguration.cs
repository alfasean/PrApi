using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskApi.Domain.Entities;
using TaskApi.Infrastructure.Common;

namespace TaskApi.Infrastructure.Configuration;

public class PurchaseRequestLogConfiguration : IEntityTypeConfiguration<PurchaseRequestLog>
{
    public void Configure(EntityTypeBuilder<PurchaseRequestLog> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description).HasMaxLength(EfConstants.Length.Long).IsRequired();
        builder.Property(x => x.ActionById).HasMaxLength(EfConstants.Length.Short).IsRequired();
    }
}
