using WebStorePrototype.Server.Models.API.Keycloak.Data;

namespace WebStorePrototype.Server.Models.API.Keycloak.QueryParams
{
    public class UserProfileMetadata
    {
        public List<UserProfileAttributeMetadata> Attributes { get; set; } = null!;
        public List<UserProfileAttributeGroupMetadata> Group { get; set; } = null!;
    }
}
