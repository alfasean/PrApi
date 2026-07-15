using System;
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

public record RejectActionPurchaseRequest : IAuthorizedRequest<Result<Response>>
{
    public Guid Id { get; set; }
    public string? Notes { get; set; }
}

public class RejectActionPurchaseRequestValidator : AbstractValidator<RejectActionPurchaseRequest>
{
    public RejectActionPurchaseRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Notes).NotEmpty().MaximumLength(500);
    }
}

public class RejectActionPurchaseRequestHandler(IContext context, ISession session, IMemoryCache cache)
    : IRequestHandler<RejectActionPurchaseRequest, Result<Response>>
{
    public async Task<Result<Response>> Handle(RejectActionPurchaseRequest request, CancellationToken ct)
    {
        var pr = await context.PurchaseRequests
            .Include(x => x.Lines).ThenInclude(l => l.Candidates)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        if (pr is null) return Result.NotFound("Purchase request not found");
        if (pr.Status != PurchaseRequestStatus.WaitingApproval)
        {
            return Result.Error($"Only a WaitingApproval purchase request can be rejected (current status: {pr.Status})");
        }

        var line = pr.Lines.FirstOrDefault(l => l.Order == pr.LineOrder);
        if (line is null) return Result.Error("No active approval line found for this purchase request");

        await using var transaction = await context.Database.BeginTransactionAsync(ct);
        var now = DateTime.UtcNow;

        var history = new PurchaseRequestLineHistory
        {
            Id = Guid.NewGuid(),
            PurchaseRequestId = pr.Id,
            Type = PurchaseRequestLineType.RejectionSubmission,
            Status = PurchaseRequestLineHistoryStatus.Rejected,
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
        pr.Status = PurchaseRequestStatus.Rejected;
        pr.UpdatedAt = now;
        pr.UpdatedById = session.User.Id;

        pr.Logs.Add(new PurchaseRequestLog
        {
            Id = Guid.NewGuid(),
            PurchaseRequestId = pr.Id,
            Description = "Rejected",
            ActionById = session.User.Id,
            ActionAt = now
        });

        await context.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        cache.Remove(GetPurchaseRequestDashboardHandler.CacheKey);
        return Result.Success(new Response("Purchase request rejected"));
    }
}
