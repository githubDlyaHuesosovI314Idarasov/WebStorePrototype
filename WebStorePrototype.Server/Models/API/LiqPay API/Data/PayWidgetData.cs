using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.LiqPay_API
{
    public class PayWidgetData : AcquiringData
    {
        [JsonPropertyName("expired_date")]
        public String? ExpiredDate { get; set; }

        [JsonPropertyName("language")]
        public String? Language { get; set; }

        [JsonPropertyName("paytypes")]
        public String? Paytypes { get; set; }

        [JsonPropertyName("result_url")]
        public String? ResultUrl { get; set; }

        [JsonPropertyName("server_url")]
        public String? ServerUrl { get; set; }

        [JsonPropertyName("verifycode")]
        public String? VerifyCode { get; set; }
    }
}
