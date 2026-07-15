using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskApi.Application.Common;
using TaskApi.Application.Common.Responses;
using TaskApi.Domain.Entities.Common;
using TaskApi.Domain.Entities.Enums;

namespace TaskApi.Application.Features.PurchaseRequests.Queries;

public record GetPaginatedPurchaseRequests : IAuthorizedRequest<Result<PaginatedList<PurchaseRequestListDto>>>
{
    public int? Page { get; set; }
    public int? Size { get; set; }
    public PurchaseRequestStatus? Status { get; set; }
    public string? DepartmentId { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
}

public class GetPaginatedPurchaseRequestsHandler(IContext context)
    : IRequestHandler<GetPaginatedPurchaseRequests, Result<PaginatedList<PurchaseRequestListDto>>>
{
    public async Task<Result<PaginatedList<PurchaseRequestListDto>>> Handle(
        GetPaginatedPurchaseRequests request, CancellationToken ct)
    {
        var query = context.PurchaseRequests.AsNoTracking();

        if (request.Status.HasValue)
        {
            query = query.Where(x => x.Status == request.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.DepartmentId))
        {
            var departmentId = new DepartmentId(request.DepartmentId);
            query = query.Where(x => x.DepartmentId == departmentId);
        }

        if (request.DateFrom.HasValue)
        {
            query = query.Where(x => x.RequestDate >= request.DateFrom.Value);
        }

        if (request.DateTo.HasValue)
        {
            query = query.Where(x => x.RequestDate <= request.DateTo.Value);
        }

        var projected = query
            .OrderByDescending(x => x.RequestDate)
            .Select(x => new PurchaseRequestListDto
            {
                Id = x.Id,
                RequestNo = x.RequestNo,
                PoNumber = x.PoNumber,
                RequestDate = x.RequestDate,
                DepartmentId = x.DepartmentId.Value,
                Status = x.Status,
                GrandTotal = x.GrandTotal,
                ItemCount = x.Items.Count,
                CreatedAt = x.CreatedAt
            });

        var result = await projected.ToPaginatedListAsync(request.Page ?? 0, request.Size ?? 0, ct);
        return Result.Success(result);
    }
}
