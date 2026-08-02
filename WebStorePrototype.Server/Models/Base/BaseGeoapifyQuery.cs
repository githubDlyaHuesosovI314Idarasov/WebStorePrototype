using Refit;

namespace WebStorePrototype.Server.Models.Base
{
    public class BaseGeoapifyQuery
    {
        [AliasAs("apiKey")]
        public String ApiKey { get; set; } = null!;
    }
}
