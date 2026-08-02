using Refit;
using System.Text.Json;
using WebStorePrototype.Server.Models.Base;
using WebStorePrototype.Server.Services.API.Geoapify;
using WebStorePrototype.Server.Services.API.Geocoding_API;
using WebStorePrototype.Server.Services.Handlers;

namespace WebStorePrototype.Server.Extensions
{
    public static class GeocodingAPIServicesExtensions
    {
        public static void AddGeocodingAPIServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<BaseGeoapifyQuery>(configuration.GetSection("BaseGeoapifyQuery"));
            services.AddScoped<GeocodingService>();
            services.AddIGeocodingAPIService();
        }

        public static IServiceCollection AddIGeocodingAPIService(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            var settings = new RefitSettings() { ContentSerializer = new SystemTextJsonContentSerializer(jsonOptions)};
            services.AddRefitClient<IGeocodingAPI>()
                .ConfigureHttpClient((serviceProvider, httpClient) =>
                {
                    httpClient.BaseAddress = new Uri("https://api.geocoding.ai");
                    httpClient.Timeout = TimeSpan.FromMinutes(2);
                }).AddHttpMessageHandler<LoggingHandler>()
                .AddHttpMessageHandler<ExceptionHandler>()
                .AddHttpMessageHandler<RetryHandler>();
            return services;
        }

    }
}
