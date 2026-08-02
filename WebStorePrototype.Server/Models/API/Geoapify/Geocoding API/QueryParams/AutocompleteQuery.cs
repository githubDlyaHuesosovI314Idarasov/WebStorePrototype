using Refit;
using WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.Data;
using WebStorePrototype.Server.Models.Base;

namespace WebStorePrototype.Server.Models.API.Geoapify.Geocoding_API.QueryParams
{
    public class AutocompleteQuery : BaseGeoapifyQuery
    {
        [AliasAs("text")]
        public String Text { get; set; } = null!;

        [AliasAs("format")]
        public FileFormat Format {  get; set; }

        [AliasAs("type")]
        public LocalityType Type { get; set; }

        [AliasAs("limit")]
        public Int32 Limit { get; set; }

        [AliasAs("lang")]
        public String Language { get; set; } = "ua";

        [AliasAs("filter")]
        public String Filter { get; set; } = null!;

        [AliasAs("bias")]
        public String Bias { get; set; } = null!;

    }
}
