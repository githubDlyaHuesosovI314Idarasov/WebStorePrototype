using Microsoft.AspNetCore.Mvc;
using Refit;
using WebStorePrototype.Server.Models;
using WebStorePrototype.Server.Models.LiqPay_API;
using WebStorePrototype.Server.Models.LiqPay_API.Request;
using WebStorePrototype.Server.Models.LiqPay_API.Response;

namespace WebStorePrototype.Server.Services.API.LiqPay
{
    public interface ILiqPayAPIService
    {
        [Post("/api/request")]
        public Task<PayWidgetResponse> PayWidget([Body(BodySerializationMethod.UrlEncoded)] LiqPayRequestForm requestForm);

        [Post("/api/request")]
        public Task<RefundResponse> Refund([Body(BodySerializationMethod.UrlEncoded)] LiqPayRequestForm requestForm);

    }
}
