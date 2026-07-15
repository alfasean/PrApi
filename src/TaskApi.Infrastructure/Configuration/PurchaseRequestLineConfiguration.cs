using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskApi.Domain.Entities;

namespace TaskApi.Infrastructure.Configuration;

public class PurchaseRequestLineConfiguration : IEntityTypeConfiguration<PurchaseRequestLine>
{
    public void Configure(EntityTypeBuilder<PurchaseRequestLine> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Type).HasMaxLength(50).IsRequired();

        builder.HasMany(x => x.Candidates)
            .WithOne()
            .HasForeignKey(x => x.PurchaseRequestLineId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
