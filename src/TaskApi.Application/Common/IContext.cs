using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using TaskApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace TaskApi.Application.Common;

public interface IContext : IAsyncDisposable, IDisposable
{
    public DatabaseFacade Database { get; }

    public DbSet<User> Users { get; }
    public DbSet<Role> Roles { get; }
    public DbSet<Department> Departments { get; }
    public DbSet<Product> Products { get; }
    public DbSet<Stock> Stocks { get; }
    public DbSet<PurchaseRequest> PurchaseRequests { get; }
    public DbSet<PurchaseRequestItem> PurchaseRequestItems { get; }
    public DbSet<PurchaseRequestLine> PurchaseRequestLines { get; }
    public DbSet<PurchaseRequestLineCandidate> PurchaseRequestLineCandidates { get; }
    public DbSet<PurchaseRequestLineHistory> PurchaseRequestLineHistories { get; }
    public DbSet<PurchaseRequestLog> PurchaseRequestLogs { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    public Task BulkInsertCallerAsync<TEntity>(IEnumerable<TEntity> items) where TEntity : class;
}
