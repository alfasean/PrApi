using Ardalis.Result.AspNetCore;
using Humanizer;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using TaskApi.Application.Features.Departments;
using TaskApi.Application.Features.Departments.Command;
using TaskApi.Application.Features.Departments.Queries;
using System.Collections.Generic;
using TaskApi.Application.Common;
using TaskApi.Domain.Entities.Common;

namespace TaskApi.Api.Endpoints;

public static class DepartmentEndpoint
{
    private const string Key = "Department";

    public static void MapDepartmentEndpoints(this IEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(Key.ToLower().Kebaberize())
            .WithTags(Key.Pluralize().Titleize());

        group.MapGet("option", async (IMediator mediator, [AsParameters] GetOptionDepartmentRequest request) =>
            {
                var result = await mediator.Send(request);
                return result.ToMinimalApiResult();
            })
            .WithSummary("Get all options of departments")
            .WithDescription("Get all options of departments")
            .Produces<List<DepartmentOptionDto>>()
            .RequireAuthorization()
            .WithOpenApi();
        
        group.MapPost("", async (IMediator mediator, [FromBody] CreateDepartmentRequest request) =>
            {
                var result = await mediator.Send(request);
                return result.ToMinimalApiResult();
            })
            .WithSummary("Create a department")
            .WithDescription("Create a department")
            .Produces<Response>()
            .RequireAuthorization()
            .WithOpenApi();
        
        group.MapDelete("{id}", async (IMediator mediator, DepartmentId id) =>
            {
                var result = await mediator.Send(new DeleteDepartmentRequest { DepartmentId = id });
                return result.ToMinimalApiResult();
            })
            .WithSummary("Delete a department")
            .WithDescription("Delete a department")
            .Produces<Response>()
            .RequireAuthorization()
            .WithOpenApi();

    }
}