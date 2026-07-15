using Ardalis.Result.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using TaskApi.Application.Common.Responses;
using TaskApi.Application.Features.Products.Queries;

namespace TaskApi.Api.Endpoints;

public static class ProductEndpoint
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("products").WithTags("Products");

        group.MapGet("", async (IMediator mediator, [AsParameters] GetProducts request) =>
                (await mediator.Send(request)).ToMinimalApiResult())
            .WithSummary("List products with stock on hand")
            .Produces<PaginatedList<ProductDto>>()
            .RequireAuthorization()
            .WithOpenApi();
    }
}
