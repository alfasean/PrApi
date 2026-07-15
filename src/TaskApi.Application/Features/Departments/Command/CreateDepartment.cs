using Ardalis.Result;
using MediatR;
using FluentValidation;
using System.Threading;
using System.Threading.Tasks;
using TaskApi.Application.Common;
using TaskApi.Domain.Entities;
using TaskApi.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace TaskApi.Application.Features.Departments.Command;

public class CreateDepartmentRequest : IAuthorizedRequest<Result<Response>>
{
    public DepartmentId DepartmentId { get; set; }
    public string Name { get; set; }
    public string Initial { get; set; }
}

public class CreateDepartmentRequestValidator : AbstractValidator<CreateDepartmentRequest>
{
    public CreateDepartmentRequestValidator()
    {
        RuleFor(x => x.DepartmentId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Initial).NotEmpty();
    }
}

public class CreateDepartmentHandler(IContext context) 
    : IRequestHandler<CreateDepartmentRequest, Result<Response>> {
    public async Task<Result<Response>> Handle(CreateDepartmentRequest request, CancellationToken cancellationToken)
    {
        var department = new Department
        {
            Id = request.DepartmentId,
            Name = request.Name,
            Initial = request.Initial
        };
        await context.Departments.AddAsync(department, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return Result<Response>.Success(new Response("Department created successfully"));
    }
}