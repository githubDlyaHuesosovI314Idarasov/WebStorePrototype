namespace WebStorePrototype.Server.Models.Settings
{
    /// <summary>
    /// Transactional email has one real provider, Brevo, plus a development-only Fake mode
    /// that writes messages to the local outbox and never sends them.
    /// </summary>
    public class EmailOptions
    {
        public const String FakeMode = "Fake";
        public const String BrevoMode = "Brevo";

        /// <summary>Fake | Brevo. Empty means: Brevo when the credentials are present.</summary>
        public String? Mode { get; set; }

        /// <summary>Brevo API key (Email:ApiKey).</summary>
        public String? ApiKey { get; set; }

        /// <summary>Address of a sender verified in Brevo (Email:From).</summary>
        public String From { get; set; } = String.Empty;

        /// <summary>Optional display name; ignored when From already looks like "Name &lt;address&gt;".</summary>
        public String? FromName { get; set; }

        public Int32 TimeoutSeconds { get; set; } = 15;

        public Boolean HasCredentials =>
            !String.IsNullOrWhiteSpace(ApiKey) && From.Contains('@');
    }
}
