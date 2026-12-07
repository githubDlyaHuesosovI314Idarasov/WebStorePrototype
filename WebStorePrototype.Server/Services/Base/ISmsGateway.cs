namespace WebStorePrototype.Server.Services.Base
{
    public interface ISmsGateway
    {
        Task SendAsync(String to, String text, CancellationToken ct);
    }
}
