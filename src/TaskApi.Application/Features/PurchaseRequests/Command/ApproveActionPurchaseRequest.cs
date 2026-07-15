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
using TaskApi.Domain.Entities.Enums;
using ISession = TaskApi.Domain.Auth.Interfaces.ISession;

namespace TaskApi.Application.Features.PurchaseRequests.Command;

public record ApproveActionPurchaseRequest : IAuthorizedRequest<Result<Response>>
{
    public Guid Id { get; set; }
    public string? Notes { get; set; }
}

public class ApproveActionPurchaseRequestValidator : AbstractValidator<ApproveActionPurchaseRequest>
{
    public ApproveActionPurchaseRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Notes).MaximumLength(500);
    }
}

public class ApproveActionPurchaseRequestHandler(IContext context, ISession session, IMemoryCache cache)
    : IRequestHandler<ApproveActionPurchaseRequest, Result<Response>>
{
    public async Task<Result<Response>> Handle(ApproveActionPurchaseRequest request, CancellationToken ct)
    {
        var pr = await context.PurchaseRequests
            .Include(x => x.Items)
            .Include(x => x.Lines).ThenInclude(l => l.Candidates)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        if (pr is null) return Result.NotFound("Purchase request not found");
        if (pr.Status != PurchaseRequestStatus.WaitingApproval)
        {
            return Result.Error($"Only a WaitingApproval purchase request can be approved (current status: {pr.Status})");
        }

        var line = pr.Lines.FirstOrDefault(l => l.Order == pr.LineOrder);
        if (line is null) return Result.Error("No active approval line found for this purchase request");

        await using var transaction = await context.Database.BeginTransactionAsync(ct);
        var now = DateTime.UtcNow;

        var neededByProduct = pr.Items
            .GroupBy(i => i.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Qty));

        var productIds = neededByProduct.Keys.ToList();
        var stocks = await context.Stocks
            .Where(s => productIds.Contains(s.ProductId))
            .ToDictionaryAsync(s => s.ProductId, ct);

        foreach (var (productId, needed) in neededByProduct)
        {
            if (!stocks.TryGetValue(productId, out var stock))
            {
                return Result.Error($"No stock record found for product {productId}");
            }

            if (stock.Quantity < needed)
            {
                return Result.Error(
                    $"Insufficient stock for product {productId}: on hand {stock.Quantity}, required {needed}");
            }
        }

        foreach (var (productId, needed) in neededByProduct)
        {
            stocks[productId].Quantity -= needed;
        }

        var history = new PurchaseRequestLineHistory
        {
            Id = Guid.NewGuid(),
            PurchaseRequestId = pr.Id,
            Type = PurchaseRequestLineType.ApprovalSubmission,
            Status = PurchaseRequestLineHistoryStatus.Approved,
            Notes = request.Notes,
            ActionById = session.User.Id,
            ActionAt = now
        };
        pr.Histories.Add(history);

        var candidate = line.Candidates.FirstOrDefault();
        if (candidate is null)
        {
            candidate = new PurchaseRequestLineCandidate
            {
                Id = Guid.NewGuid(),
                PurchaseRequestLineId = line.Id
            };
            line.Candidates.Add(candidate);
        }

        candidate.PurchaseRequestLineHistoryId = history.Id;
        candidate.CandidateId = session.User.Id;

        line.IsCompleted = true;
        pr.LineOrder += 1;
        pr.Status = PurchaseRequestStatus.Approved;
        pr.PoNumber = await PurchaseRequestNumbering.NextPoNumberAsync(context, now, ct);
        pr.UpdatedAt = now;
        pr.UpdatedById = session.User.Id;

        pr.Logs.Add(new PurchaseRequestLog
        {
            Id = Guid.NewGuid(),
            PurchaseRequestId = pr.Id,
            Description = "Approved",
            ActionById = session.User.Id,
            ActionAt = now
        });

        await context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        cache.Remove(GetPurchaseRequestDashboardHandler.CacheKey);
        return Result.Success(new Response($"Purchase request approved, PO number {pr.PoNumber}"));
    }
}
