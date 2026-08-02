using System.Text.Json;
using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.API.Geoapify.Boundaries_API.Data
{
    public class GeoJsonGeometry 
    {
        [JsonPropertyName("type")]
        public String Type { get; set; } = null!;
        
        [JsonPropertyName("coordinates")]
        public JsonElement Coordinates { get; set; }

    };
}
