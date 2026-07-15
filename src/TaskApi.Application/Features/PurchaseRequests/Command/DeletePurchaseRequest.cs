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
using TaskApi.Domain.Entities.Enums;
using ISession = TaskApi.Domain.Auth.Interfaces.ISession;

namespace TaskApi.Application.Features.PurchaseRequests.Command;

public record DeletePurchaseRequest : IAuthorizedRequest<Result<Response>>
{
    public Guid Id { get; set; }
}

public class DeletePurchaseRequestValidator : AbstractValidator<DeletePurchaseRequest>
{
    public DeletePurchaseRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class DeletePurchaseRequestHandler(IContext context, IMemoryCache cache)
    : IRequestHandler<DeletePurchaseRequest, Result<Response>>
{
    public async Task<Result<Response>> Handle(DeletePurchaseRequest request, CancellationToken ct)
    {
        var pr = await context.PurchaseRequests.FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        if (pr is null) return Result.NotFound("Purchase request not found");
        if (pr.Status != PurchaseRequestStatus.Draft)
        {
            return Result.Error($"Purchase request {pr.RequestNo} is {pr.Status} and can no longer be deleted");
        }

        context.PurchaseRequests.Remove(pr);
        await context.SaveChangesAsync(ct);
        cache.Remove(GetPurchaseRequestDashboardHandler.CacheKey);
        return Result.Success(new Response("Purchase request deleted successfully"));
    }
}
