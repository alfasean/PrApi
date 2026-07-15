using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ardalis.Result;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using TaskApi.Application.Common;
using TaskApi.Application.Features.PurchaseRequests.Queries;
using TaskApi.Domain.Entities;
using TaskApi.Domain.Entities.Common;
using TaskApi.Domain.Entities.Enums;
using ISession = TaskApi.Domain.Auth.Interfaces.ISession;

namespace TaskApi.Application.Features.PurchaseRequests.Command;

public record CreatePurchaseRequest : IAuthorizedRequest<Result<Response<Guid>>>
{
    public string? DepartmentId { get; set; }
    public List<PurchaseRequestItemInput> Items { get; set; } = [];
}

public class CreatePurchaseRequestValidator : AbstractValidator<CreatePurchaseRequest>
{
    public CreatePurchaseRequestValidator()
    {
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).NotEmpty();
            item.RuleFor(i => i.Qty).GreaterThan(0);
            item.RuleFor(i => i.Price).GreaterThanOrEqualTo(0).When(i => i.Price.HasValue);
        });
    }
}

public class CreatePurchaseRequestHandler(IContext context, ISession session, IMemoryCache cache)
    : IRequestHandler<CreatePurchaseRequest, Result<Response<Guid>>>
{
    public async Task<Result<Response<Guid>>> Handle(CreatePurchaseRequest request, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var departmentId = string.IsNullOrWhiteSpace(request.DepartmentId)
            ? session.User.DepartmentId
            : new DepartmentId(request.DepartmentId);

        var purchaseRequest = new PurchaseRequest
        {
            Id = Guid.NewGuid(),
            RequestNo = await PurchaseRequestNumbering.NextRequestNoAsync(context, now, ct),
            RequestDate = now,
            DepartmentId = departmentId,
            Status = PurchaseRequestStatus.Draft,
            GrandTotal = 0,
            LineOrder = 0,
            CreatedAt = now,
            CreatedById = session.User.Id
        };

        if (request.Items.Count > 0)
        {
            var productIds = request.Items.Select(x => new ProductId(x.ProductId)).Distinct().ToList();
            var products = await context.Products
                .Where(x => productIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, ct);

            var missing = productIds.Where(id => !products.ContainsKey(id)).ToList();
            if (missing.Count > 0)
            {
                return Result.Invalid(new ValidationError($"Unknown product id(s): {string.Join(", ", missing)}"));
            }

            foreach (var input in request.Items)
            {
                var product = products[new ProductId(input.ProductId)];
                var price = input.Price ?? product.UnitPrice;
                purchaseRequest.Items.Add(new PurchaseRequestItem
                {
                    Id = Guid.NewGuid(),
                    PurchaseRequestId = purchaseRequest.Id,
                    ProductId = product.Id,
                    ItemName = product.Name,
                    Qty = input.Qty,
                    Price = price,
                    Total = price * input.Qty
                });
            }

            purchaseRequest.GrandTotal = purchaseRequest.Items.Sum(x => x.Total);
        }

        purchaseRequest.Logs.Add(new PurchaseRequestLog
        {
            Id = Guid.NewGuid(),
            PurchaseRequestId = purchaseRequest.Id,
            Description = "Create Purchase Request",
            ActionById = session.User.Id,
            ActionAt = now
        });

        await context.PurchaseRequests.AddAsync(purchaseRequest, ct);
        await context.SaveChangesAsync(ct);
        cache.Remove(GetPurchaseRequestDashboardHandler.CacheKey);

        return Result.Success(new Response<Guid>(purchaseRequest.Id, "Purchase request created successfully"));
    }
}
