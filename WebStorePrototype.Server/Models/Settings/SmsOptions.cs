namespace WebStorePrototype.Server.Models.Settings
{
    public class SmsOptions
    {
        public const String FakeMode = "Fake";
        public const String TwilioMode = "Twilio";
        public const String TwilioWithOutboxMode = "TwilioWithOutbox";

        public String? Mode { get; set; }
        public String? BaseUrl { get; set; } = "https://api.twilio.com";
        public String? AccountSid { get; set; }
        public String? AuthToken { get; set; }
        public String? FromNumber { get; set; }
        public Int32 TimeoutSeconds { get; set; } = 15;

        public Boolean HasTwilioCredentials =>
            !String.IsNullOrWhiteSpace(AccountSid) &&
            !String.IsNullOrWhiteSpace(AuthToken) &&
            !String.IsNullOrWhiteSpace(FromNumber);
    }
}
