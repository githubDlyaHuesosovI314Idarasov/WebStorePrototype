namespace WebStorePrototype.Server.Models.Settings
{
    public class VerificationOptions
    {
        public String HmacKey { get; set; } = default!;
        public TimeSpan CodeTtl { get; set; } = TimeSpan.FromMinutes(10);
        public TimeSpan ResendCooldown { get; set; } = TimeSpan.FromMinutes(1);
        public Int32 MaxAttempts { get; set; } = 5;
        public Int32 MaxSendsPerDayUser { get; set; } = 5;
        public Int32 MaxSendsPerDayTarget { get; set; } = 3;

    }
}
