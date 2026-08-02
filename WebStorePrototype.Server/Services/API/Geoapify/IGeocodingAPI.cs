using Refit;
using WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.QueryParams;
using WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.Response;
using WebStorePrototype.Server.Models.API.Geocoding_API.QueryParams;
using WebStorePrototype.Server.Models.API.Geocoding_API.Response;

namespace WebStorePrototype.Server.Services.API.Geocoding_API
{
    public interface IGeocodingAPI
    {
        [Get("/geocode/search")]
        public Task<GeocodingJsonResponse> GetForwardGeocoding([Query] ForwardGeocodingSearchQuery searchQuery);

        [Get("/geocode/search")]
        public Task<GeocodingGeoJsonResponse> GetForwardGeocodingGeoJson([Query] ForwardGeocodingSearchQuery searchQuery);

        [Get("/geocode/autocomplete")]
        public Task<AutocompleteJsonResponse> GetAutocomplete([Query] AutocompleteQuery query);

        [Get("/geocode/autocomplete")]
        public Task<AutocompleteGeoJsonResponse> GetAutocompleteGeoJson([Query] AutocompleteQuery query);
    }
}
