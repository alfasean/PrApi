using System;
using TaskApi.Domain.Entities.Common;

namespace TaskApi.Domain.Entities;

public class PurchaseRequestLineCandidate : Entity<Guid>
{
    public override Guid Id { get; set; }
    public Guid PurchaseRequestLineId { get; set; }
    public Guid? PurchaseRequestLineHistoryId { get; set; }
    public UserId? CandidateId { get; set; }
    public DepartmentId? DepartmentId { get; set; }
}
