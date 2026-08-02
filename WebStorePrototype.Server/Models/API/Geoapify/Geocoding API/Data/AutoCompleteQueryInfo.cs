using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.Data
{
    public class AutoCompleteQueryInfo
    {
        [JsonPropertyName("text")]
        public String Text { get; set; } = null!;

        [JsonPropertyName("parsed")]
        public ParsedQuery Parsed { get; set; } = null!;

    }
}
