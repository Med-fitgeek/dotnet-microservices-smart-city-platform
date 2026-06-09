namespace SmartCity.Shared.Security;

/// <summary>
/// Noms de rôles applicatifs Keycloak, préfixés "ROLE_" pour matcher la convention
/// ASP.NET Core (les policies comparent des ClaimTypes.Role, pas des rôles bruts).
/// </summary>
public static class AppRoles
{
    public const string CityAdmin = "ROLE_CITY_ADMIN";
    public const string Technician = "ROLE_TECHNICIAN";
    public const string Operator = "ROLE_OPERATOR";
    public const string Viewer = "ROLE_VIEWER";
}
