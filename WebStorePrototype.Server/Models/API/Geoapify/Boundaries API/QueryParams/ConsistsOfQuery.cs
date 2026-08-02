using Refit;
using WebStorePrototype.Server.Models.API.Geoapify.Boundaries_API.Data;
using WebStorePrototype.Server.Models.Base;

namespace WebStorePrototype.Server.Models.API.Geoapify.Boundaries_API.QueryParams
{
    public class ConsistsOfQuery : BaseGeoapifyQuery
    {
        [AliasAs("id")]
        public String Id { get; set; } = null!;

        [AliasAs("boundary")]
        public BoundaryType BoundaryType { get; set; }

        [AliasAs("sublevel")]
        public Int32 SubLevel { get; set; } = 1;

        [AliasAs("geometry")]
        public String Geometry { get; set; } = null!;

        [AliasAs("lang")]
        public Language Language { get; set; }


    }
}
