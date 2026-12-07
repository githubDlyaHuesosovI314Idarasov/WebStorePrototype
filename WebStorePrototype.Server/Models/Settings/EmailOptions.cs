namespace WebStorePrototype.Server.Models.Settings
{
    public class EmailOptions
    {
        public String? Endpoint { get; set; }
        public String? ApiKey { get; set; }
        public String From { get; set; } = "no-reply@webstore.local";
        public Int32 TimeoutSeconds { get; set; } = 15;
    }
}
