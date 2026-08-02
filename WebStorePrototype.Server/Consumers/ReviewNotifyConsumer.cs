using Contracts;
using MassTransit;

namespace WebStorePrototype.Server.Consumers
{
    public class ReviewNotifyConsumer : IConsumer<ReviewNotify>
    {
        private readonly ILogger<ReviewNotifyConsumer> _logger;
        public ReviewNotifyConsumer(ILogger<ReviewNotifyConsumer> logger)
        {
            _logger = logger;
        }
        public Task Consume(ConsumeContext<ReviewNotify> context)
        {
            _logger.LogInformation("Received ReviewNotify: {Title}", context.Message.Title);
            return Task.CompletedTask;
        }
    }
}
