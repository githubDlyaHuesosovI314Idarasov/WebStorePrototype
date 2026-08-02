namespace WebStorePrototype.Server.Models.API.Keycloak.Data
{
    public class CredentialRepresentation
    {
        public String? Id { get; set; }
        public String? Type { get; set; }
        public String? UserLabel { get; set; }
        public Int64? CreatedDate { get; set; }
        public String? SecretData { get; set; }
        public String? CredentialData { get; set; }
        public Int32? Priority { get; set; }
        public String? Value { get; set; }
        public Boolean? Temporary { get; set; }
        public String? Device { get; set; }
        public String? HashedSaltedValue { get; set; }
        public String? Salt { get; set; }
        public Int32? HashIterations { get; set; }
        public Int32? Counter { get; set; }
        public String? Algorithm { get; set; }
        public Int32? Digits { get; set; }
        public Int32? Period { get; set; }
        public Dictionary<String, Object>? Config { get; set; }
        public String? FederationLink { get; set; }

    }
}
