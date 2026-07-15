using System;
using Ardalis.Result.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using TaskApi.Application.Common;
using TaskApi.Application.Common.Responses;
using TaskApi.Application.Features.PurchaseRequests;
using TaskApi.Application.Features.PurchaseRequests.Command;
using TaskApi.Application.Features.PurchaseRequests.Queries;

namespace TaskApi.Api.Endpoints;

public static class PurchaseRequestEndpoint
{
    public static void MapPurchaseRequestEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup("purchase-requests").WithTags("Purchase Requests");

        group.MapGet("dashboard", async (IMediator mediator) =>
                (await mediator.Send(new GetPurchaseRequestDashboard())).ToMinimalApiResult())
            .WithSummary("Dashboard monitoring counts")
            .Produces<PurchaseRequestDashboardDto>()
            .RequireAuthorization()
            .WithOpenApi();

        group.MapGet("export/excel", async (IMediator mediator, [AsParameters] ExportPurchaseRequestsExcel request) =>
            {
                var result = await mediator.Send(request);
                if (!result.IsSuccess) return result.ToMinimalApiResult();
                var file = result.Value;
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithSummary("Export purchase requests to Excel")
            .RequireAuthorization()
            .WithOpenApi();

        group.MapGet("{id:guid}/export/pdf", async (IMediator mediator, Guid id) =>
            {
                var result = await mediator.Send(new ExportPurchaseRequestPdf { Id = id });
                if (!result.IsSuccess) return result.ToMinimalApiResult();
                var file = result.Value;
                return Results.File(file.Content, file.ContentType, file.FileName);
            })
            .WithSummary("Export a purchase request to PDF")
            .RequireAuthorization()
            .WithOpenApi();

        group.MapGet("", async (IMediator mediator, [AsParameters] GetPaginatedPurchaseRequests request) =>
                (await mediator.Send(request)).ToMinimalApiResult())
            .WithSummary("List purchase requests (filtered + paginated)")
            .Produces<PaginatedList<PurchaseRequestListDto>>()
            .RequireAuthorization()
            .WithOpenApi();

        group.MapGet("{id:guid}", async (IMediator mediator, Guid id) =>
                (await mediator.Send(new GetPurchaseRequestById { Id = id })).ToMinimalApiResult())
            .WithSummary("Get a purchase request by id (full detail)")
            .Produces<PurchaseRequestDetailDto>()
            .RequireAuthorization()
            .WithOpenApi();

        group.MapPost("", async (IMediator mediator, [FromBody] CreatePurchaseRequest request) =>
                (await mediator.Send(request)).ToMinimalApiResult())
            .WithSummary("Create a purchase request (Draft)")
            .Produces<Response<Guid>>()
            .RequireAuthorization()
            .WithOpenApi();

        group.MapPut("{id:guid}", async (IMediator mediator, Guid id, [FromBody] UpdatePurchaseRequest request) =>
            {
                request.Id = id;
                return (await mediator.Send(request)).ToMinimalApiResult();
            })
            .WithSummary("Update purchase request header (Draft only)")
            .Produces<Response>()
            .RequireAuthorization()
            .WithOpenApi();

        group.MapDelete("{id:guid}", async (IMediator mediator, Guid id) =>
                (await mediator.Send(new DeletePurchaseRequest { Id = id })).ToMinimalApiResult())
            .WithSummary("Delete a purchase request (Draft only)")
            .Produces<Response>()
            .RequireAuthorization()
            .WithOpenApi();

        group.MapPost("{id:guid}/items", async (IMediator mediator, Guid id, [FromBody] AddPurchaseRequestItem request) =>
            {
                request.Id = id;
                return (await mediator.Send(request)).ToMinimalApiResult();
            })
            .WithSummary("Add an item (Draft only)")
            .Produces<Response>()
            .RequireAuthorization()
            .WithOpenApi();

        group.MapPut("{id:guid}/items/{itemId:guid}",
                async (IMediator mediator, Guid id, Guid itemId, [FromBody] UpdatePurchaseRequestItem request) =>
                {
                    request.Id = id;
                    request.ItemId = itemId;
                    return (await mediator.Send(request)).ToMinimalApiResult();
                })
            .WithSummary("Update an item (Draft only)")
            .Produces<Response>()
            .RequireAuthorization()
            .WithOpenApi();

        group.MapDelete("{id:guid}/items/{itemId:guid}", async (IMediator mediator, Guid id, Guid itemId) =>
                (await mediator.Send(new DeletePurchaseRequestItem { Id = id, ItemId = itemId })).ToMinimalApiResult())
            .WithSummary("Delete an item (Draft only)")
            .Produces<Response>()
            .RequireAuthorization()
            .WithOpenApi();

        group.MapPost("{id:guid}/submit", async (IMediator mediator, Guid id) =>
                (await mediator.Send(new SubmitPurchaseRequest { Id = id })).ToMinimalApiResult())
            .WithSummary("Submit a purchase request (Draft -> WaitingApproval)")
            .Produces<Response>()
            .RequireAuthorization()
            .WithOpenApi();

        group.MapPost("{id:guid}/approve", async (IMediator mediator, Guid id, [FromBody] ApproveActionPurchaseRequest request) =>
            {
                request.Id = id;
                return (await mediator.Send(request)).ToMinimalApiResult();
            })
            .WithSummary("Approve a purchase request (fake approval)")
            .Produces<Response>()
            .RequireAuthorization()
            .WithOpenApi();

        group.MapPost("{id:guid}/reject", async (IMediator mediator, Guid id, [FromBody] RejectActionPurchaseRequest request) =>
            {
                request.Id = id;
                return (await mediator.Send(request)).ToMinimalApiResult();
            })
            .WithSummary("Reject a purchase request (fake approval)")
            .Produces<Response>()
            .RequireAuthorization()
            .WithOpenApi();
    }
}
