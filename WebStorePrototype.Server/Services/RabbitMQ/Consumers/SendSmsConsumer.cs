using Contracts.Profile;
using MassTransit;
using WebStorePrototype.Server.Models;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services.RabbitMQ.Consumers
{
    public sealed class SendSmsConsumer(ISmsGateway gateway, ILogger<SendSmsConsumer> logger) : IConsumer<SendSmsMessage>
    {
        public async Task Consume(ConsumeContext<SendSmsMessage> context)
        {
            await gateway.SendAsync(context.Message.To, NotificationTemplates.Sms(context.Message.Template, context.Message.Data), context.CancellationToken);
            logger.LogInformation("SMS sent. Template: {Template}", context.Message.Template);
        }
    }
}
