using WebStorePrototype.Server.Models.API.Geocoding_API.Data;

namespace WebStorePrototype.Server.Models.API.Geocoding_API.Response
{
    public class GeocodingJsonResponse : GeocodingResponse
    {
        public List<GeocodingResult> GeocodingResults { get; set; } = default!;
    }
}
