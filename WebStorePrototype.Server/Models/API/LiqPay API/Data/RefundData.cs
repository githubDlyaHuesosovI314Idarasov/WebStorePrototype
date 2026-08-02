using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.LiqPay_API.Request
{
    public class RefundData
    {
        [JsonPropertyName("version")]
        public String Version { get; set; } = "7";

        [JsonPropertyName("public_key")]
        public String PublicKey { get; set; } = null!;

        [JsonPropertyName("action")]
        public String Action { get; set; } = "refund";

        [JsonPropertyName("amount")]
        public Decimal Amount { get; set; }

        [JsonPropertyName("order_id")]
        public String OrderId { get; set; } = null!;
    }
}
