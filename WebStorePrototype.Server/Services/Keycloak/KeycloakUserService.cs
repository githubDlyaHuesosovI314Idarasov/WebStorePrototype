using MassTransit.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json.Nodes;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Models.Keycloak.RequestBody;
using WebStorePrototype.Server.Models.Response;
using WebStorePrototype.Server.Services.API.Keycloak;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Net.WebRequestMethods;

namespace WebStorePrototype.Server.Services.Keycloak
{
    public class KeycloakUserService
    {
        private readonly IKeycloakAdminAPI _api;
        private readonly String _realm;

        public KeycloakUserService(IKeycloakAdminAPI api, IOptions<KeycloakConfiguration> keycloakConfiguration)
        {
            _api = api;
            _realm = keycloakConfiguration.Value.Realm;
        }
        public async Task<KeycloakUser?> GetUserAsync(String userId, CancellationToken ct = default)
        {
            using var resp = await _api.GetUserAsync(_realm, userId, ct);
            if (resp.StatusCode == HttpStatusCode.NotFound) return null;
            await resp.EnsureSuccessStatusCodeAsync();

            JsonNode user = resp.Content!;

            return MapUser(user);

        }

        public async Task UpdateUserAsync(String userId , KeycloakUserUpdate update, CancellationToken ct = default)
        {
            using var getResp = await _api.GetUserAsync(_realm, userId, ct);
            await getResp.EnsureSuccessStatusCodeAsync();
            var user = getResp.Content!;

            MapUpdateUser(user, update);

            var oldEmail = user["email"]?.GetValue<string>();
            if (!String.Equals(oldEmail, update.Email, StringComparison.OrdinalIgnoreCase))
                user["emailVerified"] = false;

            using var putResp = await _api.UpdateUserAsync(_realm, userId, user, ct);
            if (putResp.StatusCode == HttpStatusCode.Conflict)
                throw new KeycloakEmailConflictException();
            // putResp.EnsureSuccessStatusCode();
        }

        public class KeycloakEmailConflictException : Exception { }

        private KeycloakUser MapUser(JsonNode user) 
        {
            return new KeycloakUser
            {
                Username = user["username"]?.GetValue<String>() ?? "",
                Email = user["email"]?.GetValue<String>(),
                FirstName = user["firstName"]?.GetValue<String>(),
                SecondName = user["lastName"]?.GetValue<String>(),
                ThirdName = user["attributes"]?["third_name"]?.AsArray().FirstOrDefault()?.GetValue<String>(),
                PhoneNumber = user["attributes"]?["phone_number"]?.AsArray().FirstOrDefault()?.GetValue<String>()
            };
        }

        private JsonNode MapUpdateUser(JsonNode user, KeycloakUserUpdate update)
        {
            user["email"] = update.Email;
            user["firstName"] = update.FirstName;
            user["lastName"] = update.LastName;

            if (user["attributes"] is not JsonObject attrs)
            {
                attrs = new JsonObject();
                user["attributes"] = attrs;
            }
            attrs["third_name"] = new JsonArray(update.ThirdName ?? "");
            attrs["phone_number"] = new JsonArray(update.PhoneNumber ?? "");
            return user;
        }

    }
}
