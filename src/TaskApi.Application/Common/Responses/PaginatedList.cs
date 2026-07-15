using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace TaskApi.Application.Common.Responses;

public record PaginatedList<T>
{
    public int TotalData { get; init; }
    public List<T> Data { get; init; } = [];
}

public static class PaginatedListHelper
{
    private const int MaxPageSize = 200;
    private const int DefaultPageSize = 15;
    private const int DefaultCurrentPage = 1;

    public static async Task<PaginatedList<T>> ToPaginatedListAsync<T>(this IQueryable<T> source, int currentPage,
        int pageSize, CancellationToken cancellationToken)
    {
        currentPage = currentPage > 0 ? currentPage : DefaultCurrentPage;
        pageSize = pageSize > 0 ? pageSize <= MaxPageSize ? pageSize : MaxPageSize : DefaultPageSize;
        var count = await source.CountAsync(cancellationToken);
        var items = await source.Skip((currentPage - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PaginatedList<T> { TotalData = count, Data = items };
    }

    public static async Task<PaginatedList<T>> ToPaginatedListAsync<T>(this IQueryable<T> source,
        CancellationToken cancellationToken)
    {
        var count = await source.CountAsync(cancellationToken);
        var items = await source.ToListAsync(cancellationToken);
        return new PaginatedList<T> { TotalData = count, Data = items };
    }
}