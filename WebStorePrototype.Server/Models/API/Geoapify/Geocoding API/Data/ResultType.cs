using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.API.Geocoding_API.Data
{
    public class ResultType
    {
        [JsonPropertyName("ResultType")]
        public String Type { get; set; } = null!;
    }
}
