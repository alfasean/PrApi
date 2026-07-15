using System;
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

public record SubmitPurchaseRequest : IAuthorizedRequest<Result<Response>>
{
    public Guid Id { get; set; }
}

public class SubmitPurchaseRequestValidator : AbstractValidator<SubmitPurchaseRequest>
{
    public SubmitPurchaseRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class SubmitPurchaseRequestHandler(IContext context, ISession session, IMemoryCache cache)
    : IRequestHandler<SubmitPurchaseRequest, Result<Response>>
{
    public async Task<Result<Response>> Handle(SubmitPurchaseRequest request, CancellationToken ct)
    {
        var pr = await context.PurchaseRequests
            .Include(x => x.Items)
            .Include(x => x.Lines)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        if (pr is null) return Result.NotFound("Purchase request not found");
        if (pr.Status != PurchaseRequestStatus.Draft)
        {
            return Result.Error($"Only a Draft purchase request can be submitted (current status: {pr.Status})");
        }

        if (pr.Items.Count == 0)
        {
            return Result.Error("A purchase request must have at least one item before submission");
        }

        var now = DateTime.UtcNow;

        var line = new PurchaseRequestLine
        {
            Id = Guid.NewGuid(),
            PurchaseRequestId = pr.Id,
            Order = 0,
            Type = PurchaseRequestLineType.InitialSubmission,
            IsCompleted = false,
            CreatedAt = now
        };
        line.Candidates.Add(new PurchaseRequestLineCandidate
        {
            Id = Guid.NewGuid(),
            PurchaseRequestLineId = line.Id,
            DepartmentId = pr.DepartmentId
        });
        pr.Lines.Add(line);

        pr.Status = PurchaseRequestStatus.WaitingApproval;
        pr.LineOrder = 0;
        pr.UpdatedAt = now;
        pr.UpdatedById = session.User.Id;

        pr.Histories.Add(new PurchaseRequestLineHistory
        {
            Id = Guid.NewGuid(),
            PurchaseRequestId = pr.Id,
            Type = PurchaseRequestLineType.InitialSubmission,
            Status = PurchaseRequestLineHistoryStatus.Submitted,
            ActionById = session.User.Id,
            ActionAt = now
        });
        pr.Logs.Add(new PurchaseRequestLog
        {
            Id = Guid.NewGuid(),
            PurchaseRequestId = pr.Id,
            Description = "Submit Purchase Request",
            ActionById = session.User.Id,
            ActionAt = now
        });

        await context.SaveChangesAsync(ct);
        cache.Remove(GetPurchaseRequestDashboardHandler.CacheKey);
        return Result.Success(new Response("Purchase request submitted for approval"));
    }
}
