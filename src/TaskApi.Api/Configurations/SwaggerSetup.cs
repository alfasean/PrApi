using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using TaskApi.Api.Common;
using TaskApi.Domain.Entities.Common;
using Swashbuckle.AspNetCore.SwaggerUI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TaskApi.Api.Configurations;

public static class SwaggerSetup
{
    public static IServiceCollection AddSwaggerSetup(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1",
                new OpenApiInfo
                {
                    Title = "TaskApi - Purchase Request API",
                    Version = "v1",
                    Description = "Internal purchase request management API"
                });
            c.DescribeAllParametersInCamelCase();
            c.OrderActionsBy(x => x.RelativePath);

            var devHeaderScheme = new OpenApiSecurityScheme
            {
                Name = DevHeaderAuthenticationHandler.HeaderName,
                Type = SecuritySchemeType.ApiKey,
                In = ParameterLocation.Header,
                Description = "User id acting as the current user (defaults to REQ01 when omitted).",
                Reference = new OpenApiReference
                {
                    Id = AuthSetup.SchemeName,
                    Type = ReferenceType.SecurityScheme
                }
            };

            c.AddSecurityDefinition(AuthSetup.SchemeName, devHeaderScheme);
            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                { devHeaderScheme, Array.Empty<string>() }
            });

            List<Type> allString = typeof(IId<string>).Assembly.GetTypes()
                .Where(type => typeof(IId<string>).IsAssignableFrom(type) && !type.IsInterface)
                .ToList();
            List<Type> allGuid = typeof(IId<Guid>).Assembly.GetTypes()
                .Where(type => typeof(IId<Guid>).IsAssignableFrom(type) && !type.IsInterface)
                .ToList();

            foreach (Type str in allString)
            {
                c.MapType(str, () => new OpenApiSchema { Type = "string" });
            }

            foreach (Type guid in allGuid)
            {
                c.MapType(guid, () => new OpenApiSchema { Type = "string", Format = "uuid" });
            }
        });
        return services;
    }

    public static IApplicationBuilder UseSwaggerSetup(this IApplicationBuilder app)
    {
        app.UseSwagger()
            .UseSwaggerUI(c =>
            {
                c.DocExpansion(DocExpansion.List);
                c.DisplayRequestDuration();
            });
        return app;
    }
}
