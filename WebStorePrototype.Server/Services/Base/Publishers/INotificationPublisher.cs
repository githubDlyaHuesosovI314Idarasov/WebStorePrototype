using Contracts.Profile;

namespace WebStorePrototype.Server.Services.Base.Publishers
{
    public interface INotificationPublisher
    {
        Task SendEmailAsync(SendEmailMessage message, CancellationToken ct);
        Task SendSmsAsync(SendSmsMessage message, CancellationToken ct);
    }
}
