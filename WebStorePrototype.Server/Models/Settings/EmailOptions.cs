namespace WebStorePrototype.Server.Models.Settings
{
    public class EmailOptions
    {
        public const String FakeMode = "Fake";
        public const String HttpMode = "Http";
        public const String HttpWithOutboxMode = "HttpWithOutbox";
        public const String BrevoMode = "Brevo";
        public const String BrevoWithOutboxMode = "BrevoWithOutbox";

        public String? Mode { get; set; }
        public String? Endpoint { get; set; }
        public String? ApiKey { get; set; }
        public String? BrevoApiKey { get; set; }
        public String? BrevoBaseUrl { get; set; } = "https://api.brevo.com";
        public String From { get; set; } = "no-reply@webstore.local";
        public String? FromName { get; set; }
        public Int32 TimeoutSeconds { get; set; } = 15;

        public Boolean HasHttpEndpoint => !String.IsNullOrWhiteSpace(Endpoint);

        public Boolean HasBrevoCredentials =>
            !String.IsNullOrWhiteSpace(BrevoApiKey) && !String.IsNullOrWhiteSpace(From);
    }
}
