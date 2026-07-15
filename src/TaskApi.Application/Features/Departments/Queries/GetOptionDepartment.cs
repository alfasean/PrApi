using Ardalis.Result;
using LinqKit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QueryKit;
using QueryKit.Configuration;
using TaskApi.Application.Common;
using TaskApi.Application.Extensions;
using TaskApi.Domain.Entities;
using TaskApi.Domain.Entities.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace TaskApi.Application.Features.Departments.Queries;

public class GetOptionDepartmentRequest : IAuthorizedRequest<Result<List<DepartmentOptionDto>>>
{
    public string? Id { get; set; }
    public string? Search { get; set; }
    public string? Filters { get; set; }
    public string? Sort { get; set; }
}

public class GetOptionDepartmentHandler(IContext context)
    : IRequestHandler<GetOptionDepartmentRequest, Result<List<DepartmentOptionDto>>>
{
    private BaseQueryKitConfiguration Configuration { get; } = new(x =>
    {
        x.Property<Department>(o => o.Name).HasQueryName("name");
    });
    
    
    public async Task<Result<List<DepartmentOptionDto>>> Handle(GetOptionDepartmentRequest req, CancellationToken ct)
    {
        var id = req.Id;
        if (!string.IsNullOrEmpty(id))
        {
            var ids = id.Split(",").Where(x => !string.IsNullOrEmpty(x)).Select(x => x.Trim())
                .Select(x => new DepartmentId(x)).ToList();
            var departmentData = await context.Departments.AsNoTracking()
                .Where(x => ids.Contains(x.Id))
                .Select(x => new DepartmentOptionDto { Id = x.Id, Name = x.Name })
                .ToListAsync(ct);
            return departmentData;
        }

        if (id == "") return new Result<List<DepartmentOptionDto>>([]);

        var query = context.Departments.AsNoTracking()
            .ApplyQueryKit(new QueryKitData
            {
                Filters = req.Filters, SortOrder = req.Sort, Configuration = Configuration
            });

        var p = PredicateBuilder.New<Department>(true);
        if (!string.IsNullOrEmpty(req.Search))
        {
            var term = $"%{req.Search.ToLower()}%";
            p.OrLike(x => x.Name, term);
        }

        var data = await query.Where(p).Select(x => new DepartmentOptionDto { Id = x.Id, Name = x.Name }).ToListAsync(ct);
        return data;
    }
}