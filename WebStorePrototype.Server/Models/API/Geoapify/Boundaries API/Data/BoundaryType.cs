using System.Text.Json.Serialization;

namespace WebStorePrototype.Server.Models.API.Geoapify.Boundaries_API.Data
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BoundaryType
    {
        [JsonStringEnumMemberName("administrative")]
        Admininstrative,

        [JsonStringEnumMemberName("postal_code")]
        PostalCode,

        [JsonStringEnumMemberName("political")]
        Political,

        [JsonStringEnumMemberName("low_emission_zone")]
        LowEmissionZone,

        [JsonStringEnumMemberName("public_transport")]
        PublicTransport,

        [JsonStringEnumMemberName("traditional")]
        Traditional,

        [JsonStringEnumMemberName("timezone")]
        Timezone,

        [JsonStringEnumMemberName("religious_administration")]
        ReligiousAdministration,

        [JsonStringEnumMemberName("religious")]
        Religious,

        [JsonStringEnumMemberName("place")]
        Place,

        [JsonStringEnumMemberName("neighborhood")]
        Neighbourhood,
        
        [JsonStringEnumMemberName("region")] 
        Region,

        [JsonStringEnumMemberName("municipality")]
        Municipality,

        [JsonStringEnumMemberName("barony")]
        Barony,

        [JsonStringEnumMemberName("town")]
        Town,

        [JsonStringEnumMemberName("health")]
        Health,

        [JsonStringEnumMemberName("historic")]
        Historic,

        [JsonStringEnumMemberName("historic:administrative")]
        HistoricAdministrative
    }
}
