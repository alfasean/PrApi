using TaskApi.Domain.Entities.Common;

namespace TaskApi.Domain.Entities;

public class Stock : Entity<StockId>
{
    public override StockId Id { get; set; }
    public required ProductId ProductId { get; set; }
    public int Quantity { get; set; }

    public Product Product { get; set; } = null!;
}
