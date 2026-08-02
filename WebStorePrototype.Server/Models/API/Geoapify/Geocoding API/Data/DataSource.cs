using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.API.Geocoding_API.Data
{
    public class Datasource
    {
        [JsonPropertyName("sourcename")]
        public String SourceName { get; set; } = null!;

        [JsonPropertyName("attribution")]
        public String Attribution { get; set; } = null!;

        [JsonPropertyName("license")]
        public String License { get; set; } = null!;

        [JsonPropertyName("url")]
        public String Url { get; set; } = null!;
    }
}
