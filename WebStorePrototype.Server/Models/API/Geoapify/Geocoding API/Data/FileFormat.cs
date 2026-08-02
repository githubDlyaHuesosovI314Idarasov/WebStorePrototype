using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.Data
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum FileFormat
    {
        [JsonStringEnumMemberName("json")]
        json,
        [JsonStringEnumMemberName("xml")]
        xml,
        [JsonStringEnumMemberName("geojson")]
        geojson
    }
}
