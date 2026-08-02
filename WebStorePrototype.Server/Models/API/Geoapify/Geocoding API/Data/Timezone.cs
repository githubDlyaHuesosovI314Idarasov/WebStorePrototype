using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.API.Geocoding_API.Data
{
    public class Timezone {

        [JsonPropertyName("name")]
        public String Name { get; set; } = null!;

        [JsonPropertyName("name_alt")]
        public String NameAlt { get; set; } = null!;

        [JsonPropertyName("offset_STD")]
        public String OffsetSTD { get; set; } = null!;

        [JsonPropertyName("offset_STD_seconds")]
        public String OffseSTDSeconds { get; set; } = null!;

        [JsonPropertyName("offset_DST")]
        public String OffsetDST { get; set; } = null!;

        [JsonPropertyName("offset_DST_seconds")]
        public String OffsetDSTSeconds { get; set; } = null!;

        [JsonPropertyName("abbreviation_STD")]
        public String AbbreviationSTD { get; set; } = null!;

        [JsonPropertyName("abbreviation_DST")]
        public String AbbreviationDST { get; set; } = null!;
    
    
    }
}
