using Ardalis.Result.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using TaskApi.Application.Common.Responses;
using TaskApi.Application.Features.Stocks.Queries;

namespace TaskApi.Api.Endpoints;

public static class StockEndpoint
{
    public static void MapStockEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("stock").WithTags("Stock");

        group.MapGet("", async (IMediator mediator, [AsParameters] GetStock request) =>
                (await mediator.Send(request)).ToMinimalApiResult())
            .WithSummary("List stock levels")
            .Produces<PaginatedList<StockDto>>()
            .RequireAuthorization()
            .WithOpenApi();
    }
}
