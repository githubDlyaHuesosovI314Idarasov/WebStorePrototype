using StackExchange.Redis;
using System.Text.Json.Serialization;
using WebStorePrototype.Server.Models.API.Geocoding_API.Data;
using ResultType = WebStorePrototype.Server.Models.API.Geocoding_API.Data.ResultType;

namespace WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.Data
{
    public class AutocompleteResult
    {
        [JsonPropertyName("lat")]
        public Double Latitude { get; set; }

        [JsonPropertyName("lon")]
        public Double Longitude { get; set; }

        [JsonPropertyName("country")]
        public String Country { get; set; } = null!;

        [JsonPropertyName("country_code")]
        public String CountryCode { get; set; } = null!;

        [JsonPropertyName("state")]
        public String State { get; set; } = null!;

        [JsonPropertyName("state_code")]
        public String StateCode { get; set; } = null!;

        [JsonPropertyName("city")]
        public String City { get; set; } = null!;

        [JsonPropertyName("postcode")]
        public String PostCode { get; set; } = null!;

        [JsonPropertyName("street")]
        public String Street { get; set; } = null!;

        [JsonPropertyName("housenumber")]
        public String HouseNumber { get; set; } = null!;

        [JsonPropertyName("suburb")]
        public String Suburb { get; set; } = null!;

        [JsonPropertyName("district")]
        public String District { get; set; } = null!;

        [JsonPropertyName("formatted")]
        public String Formatted { get; set; } = null!;

        [JsonPropertyName("address_line1")]
        public String AddressLine1 { get; set; } = null!;

        [JsonPropertyName("address_line2")]
        public String AddressLine2 { get; set;} = null!;

        [JsonPropertyName("name")]
        public String Name { get; set; } = null!;

        [JsonPropertyName("result_type")]
        public ResultType ResultType { get; set; } = null!;

        [JsonPropertyName("distance")]
        public String Distance { get; set; } = null!;

        [JsonPropertyName("rank")]
        public Rank Rank { get; set; } = null!;

        [JsonPropertyName("datasource")]
        public Datasource Datasource { get; set; } = null!;

        [JsonPropertyName("category")]
        public String Category { get; set; } = null!;

        [JsonPropertyName("timezone")]
        public Timezone Timezone { get; set; } = null!;

        [JsonPropertyName("plus_code")]
        public String PlusCode { get; set; } = null!;

        [JsonPropertyName("plus_code_short")]
        public String PlusCodeShort { get; set; } = null!;

        [JsonPropertyName("place_id")]
        public String PlaceId { get; set; } = null!;

        [JsonPropertyName("bbox")]
        public BoundingBox BoundingBox { get; set; } = null!;

        [JsonPropertyName("population")]
        public Int32 Population { get; set; }
    }
}
