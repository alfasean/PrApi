using System;
using System.Collections.Generic;
using TaskApi.Domain.Entities.Common;
using TaskApi.Domain.Entities.Enums;

namespace TaskApi.Domain.Entities;

public class PurchaseRequestLine : Entity<Guid>
{
    public override Guid Id { get; set; }
    public Guid PurchaseRequestId { get; set; }
    public int Order { get; set; }
    public PurchaseRequestLineType Type { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<PurchaseRequestLineCandidate> Candidates { get; set; } = [];
}
