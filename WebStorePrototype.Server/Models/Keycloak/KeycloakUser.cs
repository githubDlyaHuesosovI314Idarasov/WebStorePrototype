using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.Keycloak
{
    public class KeycloakUser
    {
        public String Username { get; set; } = null!;
        public String? Email { get; set; }
        public String? FirstName { get; set; }
        public String? LastName { get; set; }
        public String? ThirdName { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
        public Dictionary<String, List<String>>? Attributes { get; set; }

        [JsonPropertyName("phoneNumber")]
        public String? PhoneNumber =>
            Attributes?.TryGetValue("phoneNumber", out var values) == true
                ? values.FirstOrDefault()
                : null;
    }
}
