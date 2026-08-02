using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.API.Geocoding_API.Data
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum LocationType
    {
        [EnumMember(Value = "country")]
        Country,

        [EnumMember(Value = "state")]
        State,

        [EnumMember(Value = "city")]
        City,

        [EnumMember(Value = "postcode")]
        PostCode,

        [EnumMember(Value = "street")]
        Street,

        [EnumMember(Value = "amenity")]
        Amenity,

        [EnumMember(Value = "locality")]
        Locality
    }
}
