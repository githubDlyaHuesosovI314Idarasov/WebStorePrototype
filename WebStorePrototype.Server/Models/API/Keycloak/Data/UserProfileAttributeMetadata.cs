namespace WebStorePrototype.Server.Models.API.Keycloak.Data
{
    public class UserProfileAttributeMetadata
    {
        public String? Name { get; set; }
        public String? DisplayName { get; set; }
        public Boolean? Required { get; set; }
        public Boolean? ReadOnly { get; set; }
        public Dictionary<String, Object>? Attributes { get; set; }
        public Dictionary<String, Dictionary<String, Object>>? Validators { get; set; }
        public String? Group { get; set; }
        public Boolean? Multivalued { get; set; }
        public String? DefaultValue { get; set; }
    }
}
