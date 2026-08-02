namespace WebStorePrototype.Server.Models.API.Keycloak.Data
{
    public class IssuedVerifiableCredentialRepresentation
    {
        public String? Id { get; set; }
        public String? UserId { get; set; }
        public String? CredentailType { get; set; }
        public Int64? IssuedAt { get; set; }
        public Int64? ExpiresAt { get; set; }
        public String? ClientId { get; set; }
        public String? ClientName { get; set; }
        public String? ClientBaseUrl { get; set; }
        public String? Revision { get; set; }
    }
}
