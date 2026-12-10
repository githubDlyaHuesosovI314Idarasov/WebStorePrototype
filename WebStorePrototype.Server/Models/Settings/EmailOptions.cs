namespace WebStorePrototype.Server.Models.Settings
{
    /// <summary>
    /// Transactional email is delivered by one provider, Brevo, so there is no provider
    /// selection here: either the credentials are complete and the app starts, or it does not.
    /// </summary>
    public class EmailOptions
    {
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
