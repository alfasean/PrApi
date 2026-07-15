using System;
using System.Threading;
using System.Threading.Tasks;
using Ardalis.Result;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskApi.Application.Common;
using TaskApi.Domain.Entities;
using TaskApi.Domain.Entities.Common;
using TaskApi.Domain.Entities.Enums;
using ISession = TaskApi.Domain.Auth.Interfaces.ISession;

namespace TaskApi.Application.Features.PurchaseRequests.Command;

public record UpdatePurchaseRequest : IAuthorizedRequest<Result<Response>>
{
    public Guid Id { get; set; }
    public string? DepartmentId { get; set; }
}

public class UpdatePurchaseRequestValidator : AbstractValidator<UpdatePurchaseRequest>
{
    public UpdatePurchaseRequestValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class UpdatePurchaseRequestHandler(IContext context, ISession session)
    : IRequestHandler<UpdatePurchaseRequest, Result<Response>>
{
    public async Task<Result<Response>> Handle(UpdatePurchaseRequest request, CancellationToken ct)
    {
        var pr = await context.PurchaseRequests.FirstOrDefaultAsync(x => x.Id == request.Id, ct);
        if (pr is null) return Result.NotFound("Purchase request not found");
        if (pr.Status != PurchaseRequestStatus.Draft)
        {
            return Result.Error($"Purchase request {pr.RequestNo} is {pr.Status} and can no longer be edited");
        }

        var now = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(request.DepartmentId))
        {
            pr.DepartmentId = new DepartmentId(request.DepartmentId);
        }

        pr.UpdatedAt = now;
        pr.UpdatedById = session.User.Id;
        context.PurchaseRequestLogs.Add(new PurchaseRequestLog
        {
            Id = Guid.NewGuid(),
            PurchaseRequestId = pr.Id,
            Description = "Update Purchase Request",
            ActionById = session.User.Id,
            ActionAt = now
        });

        await context.SaveChangesAsync(ct);
        return Result.Success(new Response("Purchase request updated successfully"));
    }
}
