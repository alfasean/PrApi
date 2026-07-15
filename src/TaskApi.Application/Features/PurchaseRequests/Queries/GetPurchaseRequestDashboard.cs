using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using TaskApi.Application.Common;
using TaskApi.Domain.Entities.Enums;

namespace TaskApi.Application.Features.PurchaseRequests.Queries;

public record GetPurchaseRequestDashboard : IAuthorizedRequest<Result<PurchaseRequestDashboardDto>>;

public class GetPurchaseRequestDashboardHandler(IContext context, IMemoryCache cache)
    : IRequestHandler<GetPurchaseRequestDashboard, Result<PurchaseRequestDashboardDto>>
{
    public const string CacheKey = "purchase-request-dashboard";

    public async Task<Result<PurchaseRequestDashboardDto>> Handle(
        GetPurchaseRequestDashboard request, CancellationToken ct)
    {
        var dto = await cache.GetOrCreateAsync(CacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30);

            var grouped = await context.PurchaseRequests
                .GroupBy(x => x.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync(ct);

            int CountOf(PurchaseRequestStatus status) =>
                grouped.FirstOrDefault(x => x.Status == status)?.Count ?? 0;

            return new PurchaseRequestDashboardDto
            {
                TotalRequest = grouped.Sum(x => x.Count),
                TotalApproved = CountOf(PurchaseRequestStatus.Approved),
                TotalRejected = CountOf(PurchaseRequestStatus.Rejected),
                TotalPending = CountOf(PurchaseRequestStatus.WaitingApproval)
            };
        });

        return Result.Success(dto!);
    }
}
