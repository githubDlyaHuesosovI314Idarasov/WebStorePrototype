using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.API.Geoapify.Boundaries_API.Data
{
    public class BoundaryProperties {

        [JsonPropertyName("place_id")]
        public String PlaceId { get; set; } = null!;
        
        [JsonPropertyName("boundary")]
        public String Boundary { get; set; } = null!;
        
        [JsonPropertyName("boundary_type")]
        public String BoundaryType { get; set; } = null!;
        
        [JsonPropertyName("name")]
        public String Name { get; set; } = null!;
        
        [JsonPropertyName("country_code")]
        public String CountryCode { get; set; } = null!;
        
        [JsonPropertyName("datasource")]
        public Datasource Datasource { get; set; } = null!;

        [JsonExtensionData]
        public List<AdditionalProperty> AdditionalProperties { get; set; } = null!;
    };
}
