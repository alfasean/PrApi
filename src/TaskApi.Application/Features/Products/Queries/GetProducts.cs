using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Ardalis.Result;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskApi.Application.Common;
using TaskApi.Application.Common.Responses;

namespace TaskApi.Application.Features.Products.Queries;

public record ProductDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int StockOnHand { get; set; }
}

public record GetProducts : IAuthorizedRequest<Result<PaginatedList<ProductDto>>>
{
    public int? Page { get; set; }
    public int? Size { get; set; }
    public string? Search { get; set; }
}

public class GetProductsHandler(IContext context)
    : IRequestHandler<GetProducts, Result<PaginatedList<ProductDto>>>
{
    public async Task<Result<PaginatedList<ProductDto>>> Handle(GetProducts request, CancellationToken ct)
    {
        var query = context.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = $"%{request.Search.ToLower()}%";
            query = query.Where(x =>
                EF.Functions.Like(x.Name.ToLower(), term) || EF.Functions.Like(x.Code.ToLower(), term));
        }

        var projected = query
            .OrderBy(x => x.Code)
            .Select(x => new ProductDto
            {
                Id = x.Id.Value,
                Code = x.Code,
                Name = x.Name,
                UnitPrice = x.UnitPrice,
                StockOnHand = context.Stocks
                    .Where(s => s.ProductId == x.Id)
                    .Select(s => s.Quantity)
                    .FirstOrDefault()
            });

        var result = await projected.ToPaginatedListAsync(request.Page ?? 0, request.Size ?? 0, ct);
        return Result.Success(result);
    }
}
