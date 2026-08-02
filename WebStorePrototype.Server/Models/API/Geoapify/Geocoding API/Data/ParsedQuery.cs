using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.Data
{
    public class ParsedQuery
    {
        [JsonPropertyName("city")]
        public String City { get; set; } = null!;

        [JsonPropertyName("expected_type")]
        public String ExpectedType { get; set; } = null!;
    }
}
