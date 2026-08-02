using WebStorePrototype.Server.Services.Handlers;

namespace WebStorePrototype.Server.Extensions
{
    public static class ServiceHandlersExtenstions 
    {
        public static void AddServiceHandlers(this IServiceCollection services)
        {
            services.AddTransient<LoggingHandler>();
            services.AddTransient<ExceptionHandler>();
            services.AddTransient<RetryHandler>();
        }
    }
}
