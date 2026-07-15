using System;
using TaskApi.Domain.Entities.Common;

namespace TaskApi.Domain.Entities;

public class PurchaseRequestItem : Entity<Guid>
{
    public override Guid Id { get; set; }
    public Guid PurchaseRequestId { get; set; }
    public required ProductId ProductId { get; set; }
    public required string ItemName { get; set; }
    public int Qty { get; set; }
    public decimal Price { get; set; }
    public decimal Total { get; set; }

    public Product Product { get; set; } = null!;
}
