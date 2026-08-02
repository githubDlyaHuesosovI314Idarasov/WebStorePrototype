using Refit;
using System.Text.Json;
using WebStorePrototype.Server.Models.Settings;
using WebStorePrototype.Server.Services;
using WebStorePrototype.Server.Services.API.LiqPay;
using WebStorePrototype.Server.Services.Base;
using WebStorePrototype.Server.Services.Handlers;

namespace WebStorePrototype.Server.Extensions
{
    public static class LiqPayApiServiceExtensions
    {
        public static void AddLiqPayApiServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<LiqPayAPISettings>(configuration.GetSection("LiqPayAPI"));
            services.AddSingleton<ILiqPaySignatureService, LiqPaySignatureService>();
            services.AddILiqPayAPIService();
        }

        public static IServiceCollection AddILiqPayAPIService(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
            var settings = new RefitSettings
            {
                ContentSerializer = new SystemTextJsonContentSerializer()
            };
            services.AddRefitClient<ILiqPayAPIService>()
                .ConfigureHttpClient((serviceProvider, httpClient) =>
                {
                    httpClient.BaseAddress = new Uri("https://www.liqpay.ua");
                    httpClient.Timeout = TimeSpan.FromMinutes(2);
                })
                .AddHttpMessageHandler<LoggingHandler>()
                .AddHttpMessageHandler<ExceptionHandler>()
                .AddHttpMessageHandler<RetryHandler>();
            return services;

        }
    }
}
