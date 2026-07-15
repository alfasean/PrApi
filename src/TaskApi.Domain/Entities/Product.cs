using System;
using TaskApi.Domain.Entities.Common;

namespace TaskApi.Domain.Entities;

public class Product : Entity<ProductId>
{
    public override ProductId Id { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public decimal UnitPrice { get; set; }
    public Guid? CategoryId { get; set; }
}
