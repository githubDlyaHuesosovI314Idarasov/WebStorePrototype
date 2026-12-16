using Contracts.Profile;
using MassTransit;
using WebStorePrototype.Server.Models;
using WebStorePrototype.Server.Services.Base;

namespace WebStorePrototype.Server.Services.RabbitMQ.Consumers
{
    public sealed class SendEmailConsumer(IEmailGateway gateway, ILogger<SendEmailConsumer> logger) : IConsumer<SendEmailMessage>
    {
        public async Task Consume(ConsumeContext<SendEmailMessage> context)
        {
            var (subject, body) = NotificationTemplates.Email(context.Message.Template, context.Message.Data);
            await gateway.SendAsync(context.Message.To, subject, body, context.CancellationToken);
            logger.LogInformation("Email sent. Template: {Template}", context.Message.Template);
        }
    }
}
