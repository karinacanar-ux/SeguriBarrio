using System.Security.Claims;

namespace SeguriBarrio.Helpers
{
    public static class ClaimsExtensions
    {
        public static string? GetNombre(this ClaimsPrincipal user)
        {
            return user?.Claims?.FirstOrDefault(c => c.Type == "Nombre")?.Value;
        }
    }
}
