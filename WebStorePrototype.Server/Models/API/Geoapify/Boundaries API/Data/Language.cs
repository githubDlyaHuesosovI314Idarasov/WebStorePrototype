using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.API.Geoapify.Boundaries_API.Data
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Language
    {
        [JsonStringEnumMemberName("en")]
        English,

        [JsonStringEnumMemberName("es")]
        Spanish,

        [JsonStringEnumMemberName("fr")]
        French,

        [JsonStringEnumMemberName("de")]
        German,

        [JsonStringEnumMemberName("it")]
        Italian,

        [JsonStringEnumMemberName("uk")]
        Ukrainian
    }
}
