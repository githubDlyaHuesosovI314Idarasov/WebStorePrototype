using MediatR;
using System.Text.Json;
using WebStorePrototype.Server.Models.LiqPay_API.Request;
using WebStorePrototype.Server.Models.LiqPay_API.Response;
using WebStorePrototype.Server.Services;
using WebStorePrototype.Server.Services.API.LiqPay;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Features.LiqPay.Commands
{
    public record RefundCommand(RefundData Obj) : IRequest<RefundResponse>;

    public class RefundCommandHandler : IRequestHandler<RefundCommand, RefundResponse>
    {
        private readonly ILiqPayAPIService _liqPayService;
        private readonly ILiqPaySignatureService _signatureService;
        public RefundCommandHandler(ILiqPayAPIService liqPayService, ILiqPaySignatureService signatureService)
        {
            _liqPayService = liqPayService;
            _signatureService = signatureService;
        }
        public async Task<RefundResponse> Handle(RefundCommand request, CancellationToken cancellationToken)
        {
            var jsonString = JsonSerializer.Serialize(request.Obj);
            var data = _signatureService.EncodeToBase64(jsonString);
            var signature = _signatureService.CreateSignature(data);

            var refundRequest = new LiqPayRequestForm
            {
                Data = data,
                Signature = signature
            };

            var response = await _liqPayService.Refund(refundRequest);
            return response;
        }
    }
}
