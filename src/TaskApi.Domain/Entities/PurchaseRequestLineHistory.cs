using System;
using TaskApi.Domain.Entities.Common;
using TaskApi.Domain.Entities.Enums;

namespace TaskApi.Domain.Entities;

public class PurchaseRequestLineHistory : Entity<Guid>
{
    public override Guid Id { get; set; }
    public Guid PurchaseRequestId { get; set; }
    public PurchaseRequestLineType Type { get; set; }
    public PurchaseRequestLineHistoryStatus Status { get; set; }
    public string? Notes { get; set; }
    public required UserId ActionById { get; set; }
    public DateTime ActionAt { get; set; }
}
