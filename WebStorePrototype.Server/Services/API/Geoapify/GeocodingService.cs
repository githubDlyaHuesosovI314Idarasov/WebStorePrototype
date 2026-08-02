using WebStorePrototype.Server.Models.API.Geocoding_API.Data;
using WebStorePrototype.Server.Models.API.Geocoding_API.QueryParams;
using WebStorePrototype.Server.Models.API.Geocoding_API.Response;
using WebStorePrototype.Server.Models.Builders;
using WebStorePrototype.Server.Services.API.Geocoding_API;

namespace WebStorePrototype.Server.Services.API.Geoapify
{
    public class GeocodingService
    {
        private readonly IGeocodingAPI _geocodingAPI;
        public GeocodingService(IGeocodingAPI geocodingAPI)
        {
            _geocodingAPI = geocodingAPI;
        }

        public async Task<BoundingBox> GetBoundingAsync(String settlement)
        {
            ForwardGeocodingSearchQuery query = BuildQuery(settlement); // there must be a builder
            GeocodingJsonResponse response = await _geocodingAPI.GetForwardGeocoding(query);
            BoundingBox result = response.GeocodingResults.First(x => x.Formatted == settlement).BoundingBox;
            
            return result;
        }


        private ForwardGeocodingSearchQuery BuildQuery(String settlement) 
        {
            ForwardGeocodingSearchQuery query = new ForwardGeocodingSearchQueryBuilder()
                .Text(settlement)
                .City(settlement)
                .Build();

            return query;
        }

    }
}
