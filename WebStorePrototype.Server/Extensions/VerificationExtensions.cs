using System.Runtime.CompilerServices;
using WebStorePrototype.Server.Models.Settings;
using WebStorePrototype.Server.Services;
using WebStorePrototype.Server.Services.Base;
using WebStorePrototype.Server.Services.Base.Publishers;
using WebStorePrototype.Server.Services.RabbitMQ.Publishers;

namespace WebStorePrototype.Server.Extensions
{
    public static class VerificationExtensions 
    {
        public static void AddVerificationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<VerificationOptions>(configuration.GetSection("Verification"));
            services.Configure<PhoneOptions>(configuration.GetSection("PhoneOptions"));
            services.AddSingleton<IVerificationService, RedisVerificationService>();
            services.AddScoped<INotificationPublisher, MasstransitNotificationPublisher>();
        }
    }
}
