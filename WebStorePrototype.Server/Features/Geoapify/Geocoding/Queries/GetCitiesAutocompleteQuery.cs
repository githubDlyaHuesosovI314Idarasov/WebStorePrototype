using AutoMapper;
using DAL.Models;
using MediatR;
using Refit;
using WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.QueryParams;
using WebStorePrototype.Server.Services.API.Geocoding_API;

namespace WebStorePrototype.Server.Features.Geoapify.Geocoding.Queries
{
    public record GetCitiesAutocompleteQuery([Query] AutocompleteQuery Query) : IRequest<IEnumerable<CityInfo>>;

    public class GetCitiesAutocompleteQueryHandler : IRequestHandler<GetCitiesAutocompleteQuery, IEnumerable<CityInfo>>
    {
        private IGeocodingAPI _geocodingAPI;
        private IMapper _mappper;
        public GetCitiesAutocompleteQueryHandler(IGeocodingAPI geocodingAPI, IMapper mapper)
        {
            _geocodingAPI = geocodingAPI;
            _mappper = mapper;
        }

        public async Task<IEnumerable<CityInfo>> Handle(GetCitiesAutocompleteQuery request, CancellationToken cancellationToken)
        {
            var response = await _geocodingAPI.GetAutocomplete(request.Query);
            var result = _mappper.Map<IEnumerable<CityInfo>>(response.Results);
            return result;
        }
    }
}
