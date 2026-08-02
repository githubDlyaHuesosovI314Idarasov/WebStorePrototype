using AutoMapper;
using DAL.Models;
using MediatR;
using Refit;
using System.Text;
using WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.Data;
using WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.QueryParams;
using WebStorePrototype.Server.Models.API.Geocoding_API.Data;
using WebStorePrototype.Server.Models.Base;
using WebStorePrototype.Server.Services.API.Geoapify;
using WebStorePrototype.Server.Services.API.Geocoding_API;

namespace WebStorePrototype.Server.Features.Geoapify.Geocoding.Queries
{
    public record GetStreetsAutocompleteQuery([Query] AutocompleteQuery Query) : IRequest<IEnumerable<StreetInfo>>;

    public class GetStreetsAutocompleteQueryHandler : IRequestHandler<GetStreetsAutocompleteQuery, IEnumerable<StreetInfo>>
    {
        private readonly IGeocodingAPI _geocodingAPI;
        private IMapper _mapper;

        public GetStreetsAutocompleteQueryHandler(IGeocodingAPI geocodingAPI, IMapper mapper)
        {
            _geocodingAPI = geocodingAPI;
            _mapper = mapper;
        }
        public async Task<IEnumerable<StreetInfo>> Handle(GetStreetsAutocompleteQuery request, CancellationToken cancellationToken)
        {
            var response = await _geocodingAPI.GetAutocomplete(request.Query);
            var result = _mapper.Map<IEnumerable<StreetInfo>>(response);
            return result;
        }

    }

}
