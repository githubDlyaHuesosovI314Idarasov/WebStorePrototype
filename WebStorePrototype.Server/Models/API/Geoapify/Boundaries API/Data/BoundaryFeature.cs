using System.Collections;
using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.API.Geoapify.Boundaries_API.Data
{
    public record class BoundaryFeature {

        [JsonPropertyName("type")]
        public String Type { get; set; } = null!;

        [JsonPropertyName("properties")]
        public BoundaryProperties BoundaryProperties { get; set; } = null!;
        
        [JsonPropertyName("geometry")]
        public GeoJsonGeometry Geometry { get; set; } = null!;
        
        [JsonPropertyName("bbox")]  
        public Decimal[]? Bbox { get; set; }
    };
}
