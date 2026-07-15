using Ardalis.Result;
using MediatR;
using TaskApi.Application.Common;
using TaskApi.Domain.Entities.Common;
using System.Threading;
using System.Threading.Tasks;

namespace TaskApi.Application.Features.Departments.Command;

public class DeleteDepartmentRequest() : IAuthorizedRequest<Result<Response>>
{
    public DepartmentId DepartmentId { get; set; }
}

public class DepartmentHandler(IContext context)
    : IRequestHandler<DeleteDepartmentRequest, Result<Response>>
{
    public async Task<Result<Response>> Handle(DeleteDepartmentRequest request, CancellationToken cancellationToken)
    {
        var department = await context.Departments.FindAsync(new object[] { request.DepartmentId }, cancellationToken);
        if (department is null)
        {
            return Result<Response>.NotFound();
        }

        context.Departments.Remove(department);
        await context.SaveChangesAsync(cancellationToken);
        return Result<Response>.Success(new Response("Department deleted successfully"));
    }
}