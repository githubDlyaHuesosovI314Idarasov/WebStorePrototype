namespace WebStorePrototype.Server.Models.API.Keycloak.Data
{
    public class UserProfileAttributeGroupMetadata
    {
        public String? Name { get; set; }
        public String? DisplayHeader { get; set; }
        public String? DisplayDescriptiption { get; set; }
        public Dictionary<String, Object>? CustomHeaders { get; set; }
    }
}
