using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskApi.Domain.Entities;
using TaskApi.Infrastructure.Common;

namespace TaskApi.Infrastructure.Configuration;

public class PurchaseRequestLineCandidateConfiguration : IEntityTypeConfiguration<PurchaseRequestLineCandidate>
{
    public void Configure(EntityTypeBuilder<PurchaseRequestLineCandidate> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.CandidateId).HasMaxLength(EfConstants.Length.Short);
        builder.Property(x => x.DepartmentId).HasMaxLength(EfConstants.Length.Short);
    }
}
