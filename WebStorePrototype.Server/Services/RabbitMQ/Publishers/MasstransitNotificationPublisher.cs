using Contracts.Profile;
using MassTransit;
using WebStorePrototype.Server.Services.Base.Publishers;

namespace WebStorePrototype.Server.Services.RabbitMQ.Publishers
{
    public class MasstransitNotificationPublisher(IPublishEndpoint bus) : INotificationPublisher
    {
        public Task SendEmailAsync(SendEmailMessage message, CancellationToken ct) 
        {
            return bus.Publish(message, ct); 
        }
        public Task SendSmsAsync(SendSmsMessage message, CancellationToken ct)
        {
            return bus.Publish(message, ct);
        }
    }
}
