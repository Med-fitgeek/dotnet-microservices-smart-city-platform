using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SmartCity.Shared.Security;

/// <summary>
/// Configuration JWT/Keycloak commune à tous les services (Gateway inclus).
/// Centralise ce qui était répété dans chaque SecurityConfig.java du projet Java.
/// </summary>
public static class AuthenticationExtensions
{
    public static IServiceCollection AddKeycloakJwtAuthentication(
        this IServiceCollection services, IConfiguration configuration)
    {
        var authority = configuration["Keycloak:Authority"]
            ?? throw new InvalidOperationException("Keycloak:Authority is not configured");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = authority;
                options.RequireHttpsMetadata = configuration.GetValue("Keycloak:RequireHttps", true);

                // Les services internes ne sont pas exposés publiquement (le Gateway l'est) :
                // on ne valide pas l'audience, comme le faisait la config Spring d'origine.
                options.TokenValidationParameters.ValidateAudience = false;
            });

        services.AddTransient<IClaimsTransformation, KeycloakRoleClaimsTransformation>();

        services.AddAuthorizationBuilder()
            .AddPolicy("DeviceWrite", p => p.RequireRole(AppRoles.CityAdmin, AppRoles.Technician))
            .AddPolicy("DeviceRead", p => p.RequireRole(AppRoles.CityAdmin, AppRoles.Technician, AppRoles.Operator, AppRoles.Viewer))
            .AddPolicy("DeviceAdminOnly", p => p.RequireRole(AppRoles.CityAdmin))
            .AddPolicy("Authenticated", p => p.RequireAuthenticatedUser());

        return services;
    }
}
