using Refit;
using WebStorePrototype.Server.Models.API.Geocoding_API.Data;
using WebStorePrototype.Server.Models.Base;

namespace WebStorePrototype.Server.Models.API.Geocoding_API.QueryParams
{
    public class ForwardGeocodingSearchQuery : BaseGeoapifyQuery
    {
        [AliasAs("text")]
        public String Text { get; set; } = null!;
        
        [AliasAs("name")]
        public String Name { get; set; } = null!;
        
        [AliasAs("housenumber")]
        public String HouseNumber { get; set; } = null!;
        
        [AliasAs("street")]
        public String Street { get; set; } = null!;

        [AliasAs("postcode")]
        public String PostCode { get; set; } = null!;

        [AliasAs("city")]
        public String City { get; set; } = null!;

        [AliasAs("state")]
        public String State { get; set; } = null!;

        [AliasAs("country")]
        public String Country { get; set; } = "Ukraine";

        [AliasAs("type")]
        public LocationType Type { get; set; }

        [AliasAs("lang")]
        public String Language { get; set; } = "en";

        [AliasAs("limit")]
        public Int32 Limit { get; set; } = 5;

        [AliasAs("filter")]
        public String Filter { get; set; } = null!;

        [AliasAs("bias")]
        public String Bias { get; set; } = null!;

        [AliasAs("format")]
        public String Format { get; set; } = "json";
    }
}
