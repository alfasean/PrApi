using System;
using TaskApi.Domain.Entities;
using TaskApi.Domain.Entities.Common;

namespace TaskApi.Infrastructure;

public static class SeedData
{
    public static readonly Guid LaptopId = new("11111111-1111-1111-1111-111111111101");
    public static readonly Guid MouseId = new("11111111-1111-1111-1111-111111111102");
    public static readonly Guid KeyboardId = new("11111111-1111-1111-1111-111111111103");
    public static readonly Guid MonitorId = new("11111111-1111-1111-1111-111111111104");

    public static readonly Department[] Departments =
    [
        new() { Id = new DepartmentId("0101"), Name = "Board of Directors", Initial = "BOD" },
        new() { Id = new DepartmentId("0110"), Name = "Finance", Initial = "Fin" },
        new() { Id = new DepartmentId("0117"), Name = "Information Technology", Initial = "IT" }
    ];

    public static readonly Role[] Roles =
    [
        new() { Id = new RoleId("requester"), Name = "Requester" },
        new() { Id = new RoleId("approver"), Name = "Approver" }
    ];

    public static readonly User[] Users =
    [
        new()
        {
            Id = new UserId("REQ01"), DepartmentId = new DepartmentId("0117"),
            Name = "Requester User", Email = "requester@tob-ins.com"
        },
        new()
        {
            Id = new UserId("APP01"), DepartmentId = new DepartmentId("0110"),
            Name = "Approver User", Email = "approver@tob-ins.com"
        }
    ];

    public static readonly Product[] Products =
    [
        new() { Id = new ProductId(LaptopId), Code = "PRD-001", Name = "Laptop 14 inch", UnitPrice = 15_000_000m },
        new() { Id = new ProductId(MouseId), Code = "PRD-002", Name = "Wireless Mouse", UnitPrice = 250_000m },
        new() { Id = new ProductId(KeyboardId), Code = "PRD-003", Name = "Mechanical Keyboard", UnitPrice = 750_000m },
        new() { Id = new ProductId(MonitorId), Code = "PRD-004", Name = "27 inch Monitor", UnitPrice = 3_500_000m }
    ];

    public static readonly Stock[] Stocks =
    [
        new() { Id = new StockId(new Guid("22222222-2222-2222-2222-222222222201")), ProductId = new ProductId(LaptopId), Quantity = 25 },
        new() { Id = new StockId(new Guid("22222222-2222-2222-2222-222222222202")), ProductId = new ProductId(MouseId), Quantity = 200 },
        new() { Id = new StockId(new Guid("22222222-2222-2222-2222-222222222203")), ProductId = new ProductId(KeyboardId), Quantity = 100 },
        new() { Id = new StockId(new Guid("22222222-2222-2222-2222-222222222204")), ProductId = new ProductId(MonitorId), Quantity = 40 }
    ];
}
