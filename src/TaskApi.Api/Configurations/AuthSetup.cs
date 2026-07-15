using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskApi.Api.Common;

namespace TaskApi.Api.Configurations;

public static class AuthSetup
{
    public const string SchemeName = "DevHeader";

    public static IServiceCollection AddAuthSetup(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(SchemeName)
            .AddScheme<AuthenticationSchemeOptions, DevHeaderAuthenticationHandler>(SchemeName, null);

        services.AddAuthorization();

        return services;
    }
}
