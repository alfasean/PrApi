using Microsoft.EntityFrameworkCore;
using TaskApi.Application.Common;
using TaskApi.Domain.Entities;
using TaskApi.Domain.Entities.Common;
using TaskApi.Domain.Entities.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TaskApi.Infrastructure;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options), IContext
{
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Role> Roles { get; set; } = null!;
    public DbSet<Department> Departments { get; set; } = null!;
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Stock> Stocks { get; set; } = null!;
    public DbSet<PurchaseRequest> PurchaseRequests { get; set; } = null!;
    public DbSet<PurchaseRequestItem> PurchaseRequestItems { get; set; } = null!;
    public DbSet<PurchaseRequestLine> PurchaseRequestLines { get; set; } = null!;
    public DbSet<PurchaseRequestLineCandidate> PurchaseRequestLineCandidates { get; set; } = null!;
    public DbSet<PurchaseRequestLineHistory> PurchaseRequestLineHistories { get; set; } = null!;
    public DbSet<PurchaseRequestLog> PurchaseRequestLogs { get; set; } = null!;

    public async Task BulkInsertCallerAsync<TEntity>(IEnumerable<TEntity> items) where TEntity : class
    {
        await Set<TEntity>().AddRangeAsync(items);
        await SaveChangesAsync();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema("master");
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(IAssemblyMarker).Assembly);

        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            var primaryKey = entityType.FindPrimaryKey();
            if (primaryKey is null) continue;
            foreach (var property in primaryKey.Properties)
            {
                property.ValueGenerated = Microsoft.EntityFrameworkCore.Metadata.ValueGenerated.Never;
            }
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder.Properties<PurchaseRequestStatus>().HaveConversion<string>();
        configurationBuilder.Properties<PurchaseRequestLineType>().HaveConversion<string>();
        configurationBuilder.Properties<PurchaseRequestLineHistoryStatus>().HaveConversion<string>();

        configurationBuilder.Properties<UserId>().HaveConversion<UserId.EfCoreValueConverter>();
        configurationBuilder.Properties<RoleId>().HaveConversion<RoleId.EfCoreValueConverter>();
        configurationBuilder.Properties<DepartmentId>().HaveConversion<DepartmentId.EfCoreValueConverter>();
        configurationBuilder.Properties<ProductId>().HaveConversion<ProductId.EfCoreValueConverter>();
        configurationBuilder.Properties<StockId>().HaveConversion<StockId.EfCoreValueConverter>();
    }
}
