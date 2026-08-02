using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text.Json.Serialization;
using WebStorePrototype.Server.Models.API.Keycloak.Data;

namespace WebStorePrototype.Server.Models.API.Keycloak.QueryParams
{
    public class UserRepresentation
    {   
        public String? Id { get; set; }
        public String? UserName { get; set; }
        public String? FirstName { get; set; }
        public String? LastName { get; set; }
        public String? Email { get; set; }
        public Boolean? EmailVerified { get; set; }
        public Dictionary<String, List<String>>? Attributes { get; set; }
        public UserProfileMetadata? UserProfileMetadata { get; set; }
        public Boolean? Enabled { get; set; }
        public String? Self { get; set; }
        public String? Origin { get; set; }
        public Int64? CreatedTimestamp { get; set; }
        public Boolean? Totp { get; set; }
        public String? FederationLink { get; set; }
        public String? ServiceAccountClientId { get; set; }
        public List<CredentialRepresentation>? Credentials { get; set; }
        [JsonPropertyName("disableableCredentialTypes")]
        public HashSet<String>? DisablAableCredentialTypes { get; set; }
        public List<String>? RequiredActions { get; set; }
        public List<String>? RealmRoles { get; set; }
        public Dictionary<String, List<Object>>? ClientRoles { get; set; }
        public List<UserConsentRepresentation>? ClientConsents { get; set; }
        public Int32? NotBefore { get; set; }
        public List<UserVerifiableCredentialRepresentation>? VerifiableCredentials { get; set; }
        public List<IssuedVerifiableCredentialRepresentation>? IssuedVerifiableCredentials { get; set; }
        public Dictionary<String, List<Object>>? ApplicationRoles { get; set; }
        public List<SocialLinkRepresentation>? SocialLinks { get; set; }
        public List<String>? Group { get; set; }
        public Dictionary<String, Boolean>? Access { get; set; }


    }
}
