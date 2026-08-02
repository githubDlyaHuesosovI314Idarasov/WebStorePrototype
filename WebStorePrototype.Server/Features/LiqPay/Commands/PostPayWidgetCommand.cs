using MediatR;
using System.Text.Json;
using WebStorePrototype.Server.Models;
using WebStorePrototype.Server.Models.LiqPay_API;
using WebStorePrototype.Server.Models.LiqPay_API.Request;
using WebStorePrototype.Server.Models.LiqPay_API.Response;
using WebStorePrototype.Server.Services;
using WebStorePrototype.Server.Services.API.LiqPay;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Features.LiqPay.Commands
{
    public record PostPayWidgetCommand(PayWidgetData AcquiringData) : IRequest<PayWidgetResponse>;

    public class PostPayWidgetHandler : IRequestHandler<PostPayWidgetCommand, PayWidgetResponse>
    {
        private readonly ILiqPaySignatureService _signtureService;
        private readonly ILiqPayAPIService _apiService;

        public PostPayWidgetHandler(ILiqPaySignatureService signatureService, ILiqPayAPIService apiService)
        {
            _signtureService = signatureService;
            _apiService = apiService;
        }

        public Task<PayWidgetResponse> Handle(PostPayWidgetCommand request, CancellationToken cancellationToken)
        {
            var jsonString = JsonSerializer.Serialize(request.AcquiringData);
            var data = _signtureService.EncodeToBase64(jsonString);
            var signature = _signtureService.CreateSignature(data);

            var payWidgetRequestForm = new LiqPayRequestForm
            {
                Data = data,
                Signature = signature
            };

            var response = _apiService.PayWidget(payWidgetRequestForm);
            return response;
        }
    }
}
