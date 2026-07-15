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
using TaskApi.Domain.Entities.Enums;
using ISession = TaskApi.Domain.Auth.Interfaces.ISession;

namespace TaskApi.Application.Features.PurchaseRequests.Command;

public record UpdatePurchaseRequestItem : IAuthorizedRequest<Result<Response>>
{
    public Guid Id { get; set; }
    public Guid ItemId { get; set; }
    public int Qty { get; set; }
    public decimal? Price { get; set; }
}

public class UpdatePurchaseRequestItemValidator : AbstractValidator<UpdatePurchaseRequestItem>
{
    public UpdatePurchaseRequestItemValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ItemId).NotEmpty();
        RuleFor(x => x.Qty).GreaterThan(0);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0).When(x => x.Price.HasValue);
    }
}

public class UpdatePurchaseRequestItemHandler(IContext context, ISession session)
    : IRequestHandler<UpdatePurchaseRequestItem, Result<Response>>
{
    public async Task<Result<Response>> Handle(UpdatePurchaseRequestItem request, CancellationToken ct)
    {
        var pr = await context.PurchaseRequests
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        if (pr is null) return Result.NotFound("Purchase request not found");
        if (pr.Status != PurchaseRequestStatus.Draft)
        {
            return Result.Error($"Purchase request {pr.RequestNo} is {pr.Status} and can no longer be edited");
        }

        var item = pr.Items.FirstOrDefault(x => x.Id == request.ItemId);
        if (item is null) return Result.NotFound("Purchase request item not found");

        var now = DateTime.UtcNow;
        item.Qty = request.Qty;
        if (request.Price.HasValue) item.Price = request.Price.Value;
        item.Total = item.Price * item.Qty;

        pr.GrandTotal = pr.Items.Sum(x => x.Total);
        pr.UpdatedAt = now;
        pr.UpdatedById = session.User.Id;

        context.PurchaseRequestLogs.Add(new PurchaseRequestLog
        {
            Id = Guid.NewGuid(),
            PurchaseRequestId = pr.Id,
            Description = $"Update item {item.ItemName}",
            ActionById = session.User.Id,
            ActionAt = now
        });

        await context.SaveChangesAsync(ct);
        return Result.Success(new Response("Item updated successfully"));
    }
}
