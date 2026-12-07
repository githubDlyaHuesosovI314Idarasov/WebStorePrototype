namespace WebStorePrototype.Server.Models.Settings
{
    public class EmailOptions
    {
        public const String FakeMode = "Fake";
        public const String HttpMode = "Http";
        public const String HttpWithOutboxMode = "HttpWithOutbox";

        public String? Mode { get; set; }
        public String? Endpoint { get; set; }
        public String? ApiKey { get; set; }
        public String From { get; set; } = "no-reply@webstore.local";
        public Int32 TimeoutSeconds { get; set; } = 15;

        public Boolean HasHttpEndpoint => !String.IsNullOrWhiteSpace(Endpoint);
    }
}
