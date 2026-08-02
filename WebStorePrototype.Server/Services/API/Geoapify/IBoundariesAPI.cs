using Refit;
using WebStorePrototype.Server.Models.API.Geoapify.Boundaries_API.Data;
using WebStorePrototype.Server.Models.API.Geoapify.Boundaries_API.QueryParams;
using WebStorePrototype.Server.Models.API.Geoapify.Boundaries_API.Response;

namespace WebStorePrototype.Server.Services.API.Geoapify
{
    public interface IBoundariesAPI
    {
        [Get("/boundaries/part-of")]
        public Task<BoundaryFeatureCollection> GetPartOf([Query] PartOfQuery query);

        [Get("/boundaries/consists-of")]
        public Task<BoundaryFeatureCollection> GetConsistsOf([Query] ConsistsOfQuery query);
    }
}
