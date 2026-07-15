using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using TaskApi.Application.Auth;
using TaskApi.Application.Common;
using TaskApi.Infrastructure;
using System.Text.Json.Serialization;
using ISession = TaskApi.Domain.Auth.Interfaces.ISession;

namespace TaskApi.Api.Configurations;

public static class ApplicationSetup
{
    public static IServiceCollection AddApplicationSetup(this IServiceCollection services)
    {
        services.AddScoped<IContext, ApplicationDbContext>();
        services.AddScoped<ISession, Session>();
        services.AddMemoryCache();
        services.AddCors();

        services.Configure<JsonOptions>(opt =>
        {
            opt.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            opt.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });

        return services;
    }
}
