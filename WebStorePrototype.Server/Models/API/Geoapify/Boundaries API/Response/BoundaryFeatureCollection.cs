using System.Text.Json.Serialization;
using WebStorePrototype.Server.Models.API.Geoapify.Boundaries_API.Data;

namespace WebStorePrototype.Server.Models.API.Geoapify.Boundaries_API.Response
{
    public class BoundaryFeatureCollection {
        
        [JsonPropertyName("type")]
        public String Type { get; set; } = null!;
        
        [JsonPropertyName("features")]
        public List<BoundaryFeature> Features { get; set; } = null!;
    };
}
