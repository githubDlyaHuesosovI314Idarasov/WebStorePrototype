namespace WebStorePrototype.Server.Services.Base
{
    public interface IEmailGateway
    {
        Task SendAsync(String to, String subject, String body, CancellationToken ct);
    }
}
