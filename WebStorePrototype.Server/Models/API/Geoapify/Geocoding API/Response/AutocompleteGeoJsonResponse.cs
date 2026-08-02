using System.Text.Json.Serialization;
using WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.Data;
using WebStorePrototype.Server.Models.Base;

namespace WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.Response
{
    public class AutocompleteGeoJsonResponse : AutocompleteResponse
    {
        [JsonPropertyName("type")]
        public String Type { get; set; } = null!;

        public List<AutocompleteJsonFeature> Features { get; set; } = null!;
    }
}
