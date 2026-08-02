using WebStorePrototype.Server.Models.API.Geocoding_API.Data;

namespace WebStorePrototype.Server.Models.API.Geocoding_API.Response
{
    public class GeocodingGeoJsonResponse : GeocodingResponse
    {
        public GeocodingGeoJsonResponseType Type { get; set; }
        public GeoJsonFeature Feature { get; set; } = null!;

    };

    public enum GeocodingGeoJsonResponseType
    {
        FeatureCollection
    }
}
