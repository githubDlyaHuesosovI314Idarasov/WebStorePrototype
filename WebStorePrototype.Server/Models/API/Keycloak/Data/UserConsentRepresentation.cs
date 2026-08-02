using MassTransit;

namespace WebStorePrototype.Server.Models.API.Keycloak.Data
{
    public class UserConsentRepresentation
    {
        public String? ClientId { get; set; }
        public List<String>? GrantedClientScopes { get; set; }
        public Int64? CreatedDate { get; set; }
        public Int64? LastUpdateDate { get; set; }
        public List<String>? GrantedRealmRoles { get; set; }
    
    }
}
