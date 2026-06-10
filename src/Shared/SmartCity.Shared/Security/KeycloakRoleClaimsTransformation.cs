using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;

namespace SmartCity.Shared.Security;

/// <summary>
/// Équivalent .NET du JwtRoleConverter dupliqué dans chaque service Spring.
/// Keycloak place les rôles applicatifs dans le claim "realm_access.roles",
/// qui n'est pas un claim de rôle .NET standard : on le projette ici vers des
/// ClaimTypes.Role "ROLE_XXX" pour retrouver exactement la même convention
/// que côté Java (hasRole("CITY_ADMIN") -> ROLE_CITY_ADMIN) et pouvoir utiliser
/// [Authorize(Roles = "...")] / RequireAuthorization(policy) de façon idiomatique.
/// </summary>
public sealed class KeycloakRoleClaimsTransformation : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        var identity = principal.Identity as ClaimsIdentity;
        if (identity is null || !identity.IsAuthenticated)
        {
            return Task.FromResult(principal);
        }

        // Éviter de ré-ajouter les rôles si la transformation a déjà tourné
        // (le pipeline d'auth peut invoquer IClaimsTransformation plusieurs fois).
        if (identity.HasClaim(c => c.Type == ClaimTypes.Role))
        {
            return Task.FromResult(principal);
        }

        var realmAccessClaim = identity.FindFirst("realm_access");
        if (realmAccessClaim is null)
        {
            return Task.FromResult(principal);
        }

        try
        {
            using var doc = JsonDocument.Parse(realmAccessClaim.Value);
            if (doc.RootElement.TryGetProperty("roles", out var rolesElement) &&
                rolesElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var role in rolesElement.EnumerateArray())
                {
                    var roleName = role.GetString();
                    if (!string.IsNullOrWhiteSpace(roleName))
                    {
                        identity.AddClaim(new Claim(ClaimTypes.Role, $"ROLE_{roleName}"));
                    }
                }
            }
        }
        catch (JsonException)
        {
            // realm_access malformé : on ignore silencieusement, l'utilisateur reste authentifié
            // mais sans rôle -> les policies basées sur les rôles le rejetteront (fail-closed).
        }

        return Task.FromResult(principal);
    }
}
