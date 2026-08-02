namespace WebStorePrototype.Server.Models.API.Keycloak.Data
{
    public class UserVerifiableCredentialRepresentation
    {
        public String? CredetialScopeName { get; set; }
        public String? CredentialConfigurationId { get; set; }
        public String? Revision { get; set; }
        public Int64? CreatedDate { get; set; }
        public Int64? UpdatedDate { get; set; }
        public Dictionary<String, List<Object>>? UserAttributes { get; set; }
    }
}
