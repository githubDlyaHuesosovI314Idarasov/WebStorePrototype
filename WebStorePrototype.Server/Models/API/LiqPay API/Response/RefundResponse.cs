namespace WebStorePrototype.Server.Models.LiqPay_API.Response
{
    public record RefundResponse(
        String Result,
        Boolean WaitAmount,
        String Action,
        Decimal PaymentNumber,
        String Status);
}
