using EntityFramework.Exceptions.PostgreSQL;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using TaskApi.Infrastructure;

namespace TaskApi.Api.Configurations;

public static class PersistenceSetup
{
    public static IServiceCollection AddPersistenceSetup(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHostedService<DbInitializer<ApplicationDbContext>>();
        var connectionString = configuration.GetConnectionString("PostgresConnection");
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.UseNodaTime();
        var dataSource = dataSourceBuilder.Build();
        services.AddDbContextPool<ApplicationDbContext>(o =>
        {
            o.UseNpgsql(dataSource, b =>
            {
                b.UseNodaTime();
                b.MigrationsHistoryTable("__EFMigrationsHistory", dataSourceBuilder.ConnectionStringBuilder.SearchPath);
            });
            o.UseExceptionProcessor();
            o.ReplaceService<IHistoryRepository, CamelCaseHistoryContext>();
            o.UseSnakeCaseNamingConvention();
            o.EnableSensitiveDataLogging();
        });

        return services;
    }
}