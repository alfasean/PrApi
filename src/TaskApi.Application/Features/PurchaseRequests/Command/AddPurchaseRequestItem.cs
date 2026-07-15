using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ardalis.Result;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskApi.Application.Common;
using TaskApi.Domain.Entities;
using TaskApi.Domain.Entities.Common;
using TaskApi.Domain.Entities.Enums;
using ISession = TaskApi.Domain.Auth.Interfaces.ISession;

namespace TaskApi.Application.Features.PurchaseRequests.Command;

public record AddPurchaseRequestItem : IAuthorizedRequest<Result<Response>>
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public int Qty { get; set; }
    public decimal? Price { get; set; }
}

public class AddPurchaseRequestItemValidator : AbstractValidator<AddPurchaseRequestItem>
{
    public AddPurchaseRequestItemValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Qty).GreaterThan(0);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0).When(x => x.Price.HasValue);
    }
}

public class AddPurchaseRequestItemHandler(IContext context, ISession session)
    : IRequestHandler<AddPurchaseRequestItem, Result<Response>>
{
    public async Task<Result<Response>> Handle(AddPurchaseRequestItem request, CancellationToken ct)
    {
        var pr = await context.PurchaseRequests
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        if (pr is null) return Result.NotFound("Purchase request not found");
        if (pr.Status != PurchaseRequestStatus.Draft)
        {
            return Result.Error($"Purchase request {pr.RequestNo} is {pr.Status} and can no longer be edited");
        }

        var productId = new ProductId(request.ProductId);
        var product = await context.Products.FirstOrDefaultAsync(x => x.Id == productId, ct);
        if (product is null) return Result.Invalid(new ValidationError($"Unknown product id: {request.ProductId}"));

        var now = DateTime.UtcNow;
        var price = request.Price ?? product.UnitPrice;
        pr.Items.Add(new PurchaseRequestItem
        {
            Id = Guid.NewGuid(),
            PurchaseRequestId = pr.Id,
            ProductId = product.Id,
            ItemName = product.Name,
            Qty = request.Qty,
            Price = price,
            Total = price * request.Qty
        });
        pr.GrandTotal = pr.Items.Sum(x => x.Total);
        pr.UpdatedAt = now;
        pr.UpdatedById = session.User.Id;

        context.PurchaseRequestLogs.Add(new PurchaseRequestLog
        {
            Id = Guid.NewGuid(),
            PurchaseRequestId = pr.Id,
            Description = $"Add item {product.Name}",
            ActionById = session.User.Id,
            ActionAt = now
        });

        await context.SaveChangesAsync(ct);
        return Result.Success(new Response("Item added successfully"));
    }
}
