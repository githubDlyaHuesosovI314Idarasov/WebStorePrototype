using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.LiqPay_API.Data
{
    public class GooglePayData : AcquiringData 
    {
        [JsonPropertyName("paytype")]
        public String Paytype { get; set; } = "gpay";

        [JsonPropertyName("gpay_token")]
        public String GpayToken { get; set; } = null!;

        [JsonPropertyName("action")]
        public override String Action { get => "pay"; set => base.Action = value; }

        [JsonPropertyName("language")]
        public String? Language { get; set; }

        [JsonPropertyName("result_url")]
        public String? ResultUrl { get; set; }

        [JsonPropertyName("server_url")]
        public String? ServerUrl { get; set; }
    }
}
