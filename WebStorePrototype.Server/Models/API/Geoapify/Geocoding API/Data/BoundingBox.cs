using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.API.Geocoding_API.Data
{
    public class BoundingBox
    {
        [JsonPropertyName("lon1")]
        public Decimal Lon1 { get; set; }

        [JsonPropertyName("lat1")]
        public Decimal Lat1 { get; set; }

        [JsonPropertyName("lon2")]
        public Decimal Lon2 { get; set; }

        [JsonPropertyName("lat2")]
        public Decimal Lat2 { get; set; }
    }
}
