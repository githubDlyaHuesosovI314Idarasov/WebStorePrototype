using System.Text.Json.Serialization;
using WebStorePrototype.Server.Models.API.Geoapify.Boundaries_API.Data;
using WebStorePrototype.Server.Models.API.Geocoding_API.Data;

namespace WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.Data
{
    public class AutocompleteJsonFeature
    {
        [JsonPropertyName("type")]
        public String Type { get; set; } = null!;

        [JsonPropertyName("properties")]
        public AutocompleteResult Properties { get; set; } = null!;

        [JsonPropertyName("geometry")]
        public GeoJsonGeometry Geometry { get; set; } = null!;

        [JsonPropertyName("bbox")]
        public BoundingBox BoundingBox { get; set; } = null!;

    }
}
