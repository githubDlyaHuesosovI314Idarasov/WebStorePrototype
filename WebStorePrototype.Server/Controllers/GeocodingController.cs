using DAL.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using WebStorePrototype.Server.Features.Geoapify.Geocoding.Queries;
using WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.QueryParams;
using WebStorePrototype.Server.Models.API.Geocoding_API.QueryParams;
using WebStorePrototype.Server.Models.API.Geocoding_API.Response;

namespace WebStorePrototype.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeocodingController : ControllerBase
    {
        public IMediator _mediator;
        public GeocodingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<GeocodingResponse> GetCoordinates([FromQuery] ForwardGeocodingSearchQuery query)
        {
            var result = await _mediator.Send(new ForwardGeocodingQuery(query));
            return result;
        }

        [HttpGet("autocomplete/cities")]
        public async Task<IEnumerable<CityInfo>> GetAutocompleteSettlements([FromQuery] AutocompleteQuery query)
        {
            var result = await _mediator.Send(new GetCitiesAutocompleteQuery(query));
            return result;
        }

        [HttpGet("autocomplete/streets")]
        public async Task<IEnumerable<StreetInfo>> GetAutocompleteStreets([FromQuery] AutocompleteQuery query)
        {
            var result = await _mediator.Send(new GetStreetsAutocompleteQuery(query));
            return result;
        }
    
    }
}
