using Microsoft.IdentityModel.Tokens;
using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models
{
    public class AcquiringData
    {
        [JsonPropertyName("version")]
        public Decimal Version { get; set; } = 7;

        [JsonPropertyName("public_key")]
        public String PublicKey { get; set; } = null!;
        
        [JsonPropertyName("action")]
        public virtual String Action { get; set; } = null!;
        
        [JsonPropertyName("amount")]
        public Decimal Amount { get; set; }

        [JsonPropertyName("currency")]
        public String Currency { get; set; } = null!;
        
        [JsonPropertyName("description")]
        public String Description { get; set; } = null!;

        [JsonPropertyName("order_id")]
        public String OrderId { get; set; } = null!;
    }
}
