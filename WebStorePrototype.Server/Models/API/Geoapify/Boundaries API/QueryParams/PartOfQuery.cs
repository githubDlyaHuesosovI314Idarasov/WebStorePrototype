using Refit;
using WebStorePrototype.Server.Models.API.Geoapify.Boundaries_API.Data;
using WebStorePrototype.Server.Models.Base;

namespace WebStorePrototype.Server.Models.API.Geoapify.Boundaries_API.QueryParams
{
    public class PartOfQuery : BaseGeoapifyQuery
    {
        [AliasAs("id")]
        public String Id { get; set; } = null!;

        [AliasAs("lat")]
        public Decimal Lat { get; set; }

        [AliasAs("lon")]
        public Decimal Lon { get; set; }

        [AliasAs("osm_id")]
        public Decimal OsmId { get; set; }

        [AliasAs("osm_type")]
        public OpenStreetMapType OsmType { get; set; }

        [AliasAs("boundaries")]
        public String[] Boundaries { get; set; } = null!;

        [AliasAs("geometry")]
        public String Geometry { get; set; } = null!;
        
        [AliasAs("lang")]
        public Language Language { get; set; }
    
    }

}
