using Refit;

namespace WebStorePrototype.Server.Models.LiqPay_API.Request
{
    public class LiqPayRequestForm
    {
        [AliasAs("data")]
        public String Data { get; set; } = null!;

        [AliasAs("signature")]
        public String Signature { get; set; } = null!;
    }
}
