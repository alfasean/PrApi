using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskApi.Application.Common;

namespace TaskApi.Application.Features.PurchaseRequests.Queries;

public record GetPurchaseRequestById : IAuthorizedRequest<Result<PurchaseRequestDetailDto>>
{
    public Guid Id { get; set; }
}

public class GetPurchaseRequestByIdHandler(IContext context)
    : IRequestHandler<GetPurchaseRequestById, Result<PurchaseRequestDetailDto>>
{
    public async Task<Result<PurchaseRequestDetailDto>> Handle(GetPurchaseRequestById request, CancellationToken ct)
    {
        var pr = await context.PurchaseRequests
            .AsNoTracking()
            .Include(x => x.Items)
            .Include(x => x.Lines).ThenInclude(l => l.Candidates)
            .Include(x => x.Histories)
            .Include(x => x.Logs)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (pr is null) return Result.NotFound("Purchase request not found");

        var dto = new PurchaseRequestDetailDto
        {
            Id = pr.Id,
            RequestNo = pr.RequestNo,
            PoNumber = pr.PoNumber,
            RequestDate = pr.RequestDate,
            DepartmentId = pr.DepartmentId.Value,
            Status = pr.Status,
            GrandTotal = pr.GrandTotal,
            LineOrder = pr.LineOrder,
            CreatedAt = pr.CreatedAt,
            CreatedById = pr.CreatedById?.Value,
            UpdatedAt = pr.UpdatedAt,
            UpdatedById = pr.UpdatedById?.Value,
            Items = pr.Items.Select(i => new PurchaseRequestItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId.Value,
                ItemName = i.ItemName,
                Qty = i.Qty,
                Price = i.Price,
                Total = i.Total
            }).ToList(),
            Lines = pr.Lines.OrderBy(l => l.Order).Select(l => new PurchaseRequestLineDto
            {
                Id = l.Id,
                Order = l.Order,
                Type = l.Type,
                IsCompleted = l.IsCompleted,
                CreatedAt = l.CreatedAt,
                Candidates = l.Candidates.Select(c => new PurchaseRequestCandidateDto
                {
                    Id = c.Id,
                    PurchaseRequestLineHistoryId = c.PurchaseRequestLineHistoryId,
                    CandidateId = c.CandidateId?.Value,
                    DepartmentId = c.DepartmentId?.Value
                }).ToList()
            }).ToList(),
            Histories = pr.Histories.OrderBy(h => h.ActionAt).Select(h => new PurchaseRequestHistoryDto
            {
                Id = h.Id,
                Type = h.Type,
                Status = h.Status,
                Notes = h.Notes,
                ActionById = h.ActionById.Value,
                ActionAt = h.ActionAt
            }).ToList(),
            Logs = pr.Logs.OrderBy(l => l.ActionAt).Select(l => new PurchaseRequestLogDto
            {
                Id = l.Id,
                Description = l.Description,
                ActionById = l.ActionById.Value,
                ActionAt = l.ActionAt
            }).ToList()
        };

        return Result.Success(dto);
    }
}
