using System.Text.Json.Serialization;
using WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.Data;
using WebStorePrototype.Server.Models.Base;

namespace WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.Response
{
    public class AutocompleteJsonResponse : AutocompleteResponse
    {
        [JsonPropertyName("results")]
        public List<AutocompleteResult> Results { get; set; } = default!;
    }
}
