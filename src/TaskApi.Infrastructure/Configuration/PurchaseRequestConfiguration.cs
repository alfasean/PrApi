using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskApi.Domain.Entities;
using TaskApi.Infrastructure.Common;

namespace TaskApi.Infrastructure.Configuration;

public class PurchaseRequestConfiguration : IEntityTypeConfiguration<PurchaseRequest>
{
    public void Configure(EntityTypeBuilder<PurchaseRequest> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => x.RequestNo).IsUnique();

        builder.Property(x => x.RequestNo).HasMaxLength(EfConstants.Length.Short).IsRequired();
        builder.Property(x => x.PoNumber).HasMaxLength(EfConstants.Length.Short);
        builder.Property(x => x.Status).HasMaxLength(EfConstants.Length.Short).IsRequired();
        builder.Property(x => x.DepartmentId).HasMaxLength(EfConstants.Length.Short).IsRequired();
        builder.Property(x => x.GrandTotal).HasPrecision(18, 2);

        builder.HasOne<Department>()
            .WithMany()
            .HasForeignKey(x => x.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Items)
            .WithOne()
            .HasForeignKey(x => x.PurchaseRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Lines)
            .WithOne()
            .HasForeignKey(x => x.PurchaseRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Histories)
            .WithOne()
            .HasForeignKey(x => x.PurchaseRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Logs)
            .WithOne()
            .HasForeignKey(x => x.PurchaseRequestId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
