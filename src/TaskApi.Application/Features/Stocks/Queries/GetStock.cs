using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskApi.Application.Common;
using TaskApi.Application.Common.Responses;

namespace TaskApi.Application.Features.Stocks.Queries;

public record StockDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public record GetStock : IAuthorizedRequest<Result<PaginatedList<StockDto>>>
{
    public int? Page { get; set; }
    public int? Size { get; set; }
}

public class GetStockHandler(IContext context)
    : IRequestHandler<GetStock, Result<PaginatedList<StockDto>>>
{
    public async Task<Result<PaginatedList<StockDto>>> Handle(GetStock request, CancellationToken ct)
    {
        var projected = context.Stocks
            .AsNoTracking()
            .OrderBy(x => x.Product.Code)
            .Select(x => new StockDto
            {
                Id = x.Id.Value,
                ProductId = x.ProductId.Value,
                ProductCode = x.Product.Code,
                ProductName = x.Product.Name,
                Quantity = x.Quantity
            });

        var result = await projected.ToPaginatedListAsync(request.Page ?? 0, request.Size ?? 0, ct);
        return Result.Success(result);
    }
}
