using System.Text.Json.Serialization;
using WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.Data;

namespace WebStorePrototype.Server.Models.Base
{
    public class AutocompleteResponse
    {
        [JsonPropertyName("query")]
        public AutoCompleteQueryInfo Query { get; set; } = null!;
    }
}
