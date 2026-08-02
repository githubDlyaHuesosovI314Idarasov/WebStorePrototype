using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.API.Geocoding_API.Data
{
    public class Rank
    {
        [JsonPropertyName("confidence")]
        public Decimal Confidence { get; set; }

        [JsonPropertyName("confidence_city_level")]
        public Decimal ConfidenceCityLevel { get; set; }

        [JsonPropertyName("confidence_street_level")]
        public Decimal ConfidenceStreetLevel { get; set; }

        [JsonPropertyName("confidence_building_level")]
        public Decimal ConfidenceBuildingLevel { get; set; }

        [JsonPropertyName("match_type")]
        public String MatchType { get; set; } = null!;
    }
}
