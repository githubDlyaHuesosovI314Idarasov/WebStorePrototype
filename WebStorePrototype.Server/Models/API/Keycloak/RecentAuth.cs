using System.Security.Claims;

namespace WebStorePrototype.Server.Models.API.Keycloak
{
    public static class RecentAuth
    {
        public static Boolean IsFresh(ClaimsPrincipal user, TimeSpan maxAge)
        {
            if (!Int64.TryParse(user.FindFirst("auth_time")?.Value, out var seconds))
            {
                return false;
            }
            return DateTimeOffset.UtcNow - DateTimeOffset.FromUnixTimeSeconds(seconds) <= maxAge;
        }
    }
} 
