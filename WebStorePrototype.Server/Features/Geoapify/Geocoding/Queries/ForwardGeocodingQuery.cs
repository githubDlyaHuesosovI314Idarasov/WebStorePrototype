using MediatR;
using Refit;
using WebStorePrototype.Server.Models.API.Geocoding_API.QueryParams;
using WebStorePrototype.Server.Models.API.Geocoding_API.Response;
using WebStorePrototype.Server.Services.API.Geocoding_API;

namespace WebStorePrototype.Server.Features.Geoapify.Geocoding.Queries
{
    public record ForwardGeocodingQuery([Query] ForwardGeocodingSearchQuery Query) : IRequest<GeocodingResponse>;

    public class ForwardGeocodingQueryHandler : IRequestHandler<ForwardGeocodingQuery, GeocodingResponse>
    {
        private readonly IGeocodingAPI _geocodingAPI;
        public ForwardGeocodingQueryHandler(IGeocodingAPI geocodingAPI)
        {
            _geocodingAPI = geocodingAPI;
        }
        public async Task<GeocodingResponse> Handle(ForwardGeocodingQuery request, CancellationToken cancellationToken)
        {
            var response = await _geocodingAPI.GetForwardGeocoding(request.Query);
            return response;
        }
    }

}
