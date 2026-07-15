using System;
using TaskApi.Domain.Entities.Common;

namespace TaskApi.Domain.Entities;

public class PurchaseRequestLog : Entity<Guid>
{
    public override Guid Id { get; set; }
    public Guid PurchaseRequestId { get; set; }
    public required string Description { get; set; }
    public required UserId ActionById { get; set; }
    public DateTime ActionAt { get; set; }
}
