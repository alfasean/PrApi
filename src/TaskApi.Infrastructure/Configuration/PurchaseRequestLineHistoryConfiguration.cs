using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskApi.Domain.Entities;
using TaskApi.Infrastructure.Common;

namespace TaskApi.Infrastructure.Configuration;

public class PurchaseRequestLineHistoryConfiguration : IEntityTypeConfiguration<PurchaseRequestLineHistory>
{
    public void Configure(EntityTypeBuilder<PurchaseRequestLineHistory> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Type).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Notes).HasMaxLength(500);
        builder.Property(x => x.ActionById).HasMaxLength(EfConstants.Length.Short).IsRequired();
    }
}
