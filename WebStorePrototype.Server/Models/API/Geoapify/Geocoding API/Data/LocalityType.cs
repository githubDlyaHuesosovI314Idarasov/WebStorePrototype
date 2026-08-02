using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.Data
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum LocalityType
    {
        [JsonStringEnumMemberName("country")]
        Country,

        [JsonStringEnumMemberName("state")]
        State,

        [JsonStringEnumMemberName("city")]
        City,

        [JsonStringEnumMemberName("postcode")]
        PostCode,

        [JsonStringEnumMemberName("street")]
        Street,

        [JsonStringEnumMemberName("amenity")]
        Amenity,

        [JsonStringEnumMemberName("locality")]
        Locality,
    }
}
