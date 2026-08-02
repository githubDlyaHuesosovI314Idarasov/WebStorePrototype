using MassTransit.Configuration;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Options;
using Refit;
using System.Runtime;
using System.Text.Json;
using WebStorePrototype.Server.Models.Settings;
using WebStorePrototype.Server.Services;
using WebStorePrototype.Server.Services.API.CRM;
using WebStorePrototype.Server.Services.Base;
using WebStorePrototype.Server.Services.Handlers;

namespace WebStorePrototype.Server.Extensions
{
    public static class CRMApiServiceExtensions
    {
        public static void AddCRMServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<CRMSettings>(configuration.GetSection("CRMSettings"));
            services.AddAllCRMApiServices();
        }
        
        private static void AddAllCRMApiServices(this IServiceCollection services)
        {
            services.AddIClientAPIService();
            services.AddITransfersAPIService();
            services.AddIAgreementsAPIService();
            services.AddIContractorsAPIService();
            services.AddIDeliveriesAPIService();
            services.AddIMaterialsAPIService();
            services.AddIOfficesAPIService();
            services.AddIPaymentsAPIService();
            services.AddIProductsAPIService();
            services.AddISourcesAPIService();
            services.AddITasksAPIService();
            services.AddIUsersAPIService();
        }

        
        private static void AddIClientAPIService(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
            var settings = new RefitSettings() { ContentSerializer = new SystemTextJsonContentSerializer(jsonOptions) };
            services.AddRefitClient<IClientsAPIService>(settings).ConfigureHttpClient((serviceProvider, httpClient) =>
            {
                var settings = serviceProvider.GetRequiredService<IOptions<CRMSettings>>().Value;

                httpClient.BaseAddress = new Uri(settings.Entrypoint);
                httpClient.DefaultRequestHeaders.Add("X-Auth-Token", settings.ApiKey);
                httpClient.Timeout = TimeSpan.FromMinutes(4);
            })
            .AddHttpMessageHandler<LoggingHandler>()
            .AddHttpMessageHandler<ExceptionHandler>()
            .AddHttpMessageHandler<RetryHandler>();
        }

        private static void AddITransfersAPIService(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
            var settings = new RefitSettings() { ContentSerializer = new SystemTextJsonContentSerializer(jsonOptions) };
            services.AddRefitClient<ITransfersAPIService>(settings).ConfigureHttpClient((serviceProvider, httpClient) =>
            {
                var settings = serviceProvider.GetRequiredService<IOptions<CRMSettings>>().Value;

                httpClient.BaseAddress = new Uri(settings.Entrypoint);
                httpClient.DefaultRequestHeaders.Add("X-Auth-Token", settings.ApiKey);
                httpClient.Timeout = TimeSpan.FromMinutes(4);
            })
            .AddHttpMessageHandler<LoggingHandler>()
            .AddHttpMessageHandler<ExceptionHandler>()
            .AddHttpMessageHandler<RetryHandler>();
        }

        private static void AddIAgreementsAPIService(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
            var settings = new RefitSettings() { ContentSerializer = new SystemTextJsonContentSerializer(jsonOptions) };
            services.AddRefitClient<IAgreementsAPIService>(settings).ConfigureHttpClient((serviceProvider, httpClient) => {

                var settings = serviceProvider.GetRequiredService<IOptions<CRMSettings>>().Value;

                httpClient.BaseAddress = new Uri(settings.Entrypoint);
                httpClient.DefaultRequestHeaders.Add("X-Auth-Token", settings.ApiKey);
                httpClient.Timeout = TimeSpan.FromMinutes(4);
            })
            .AddHttpMessageHandler<LoggingHandler>()
            .AddHttpMessageHandler<ExceptionHandler>()
            .AddHttpMessageHandler<RetryHandler>();
        }

        private static void AddIContractorsAPIService(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
            var settings = new RefitSettings() { ContentSerializer = new SystemTextJsonContentSerializer(jsonOptions) };
            services.AddRefitClient<IContractorsAPIService>(settings).ConfigureHttpClient((serviceProvider, httpClient) => {

                var settings = serviceProvider.GetRequiredService<IOptions<CRMSettings>>().Value;

                httpClient.BaseAddress = new Uri(settings.Entrypoint);
                httpClient.DefaultRequestHeaders.Add("X-Auth-Token", settings.ApiKey);
                httpClient.Timeout = TimeSpan.FromMinutes(4);
            })
            .AddHttpMessageHandler<LoggingHandler>()
            .AddHttpMessageHandler<ExceptionHandler>()
            .AddHttpMessageHandler<RetryHandler>();
        }

        private static void AddIDeliveriesAPIService(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
            var settings = new RefitSettings() { ContentSerializer = new SystemTextJsonContentSerializer(jsonOptions) };
            services.AddRefitClient<IDeliveriesAPIService>(settings).ConfigureHttpClient((serviceProvider, httpClient) => {

                var settings = serviceProvider.GetRequiredService<IOptions<CRMSettings>>().Value;

                httpClient.BaseAddress = new Uri(settings.Entrypoint);
                httpClient.DefaultRequestHeaders.Add("X-Auth-Token", settings.ApiKey);
                httpClient.Timeout = TimeSpan.FromMinutes(4);
            })
            .AddHttpMessageHandler<LoggingHandler>()
            .AddHttpMessageHandler<ExceptionHandler>()
            .AddHttpMessageHandler<RetryHandler>();
        }

        private static void AddIMaterialsAPIService(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
            var settings = new RefitSettings() { ContentSerializer = new SystemTextJsonContentSerializer(jsonOptions) };
            services.AddRefitClient<IMaterialsAPIService>(settings).ConfigureHttpClient((serviceProvider, httpClient) => {

                var settings = serviceProvider.GetRequiredService<IOptions<CRMSettings>>().Value;

                httpClient.BaseAddress = new Uri(settings.Entrypoint);
                httpClient.DefaultRequestHeaders.Add("X-Auth-Token", settings.ApiKey);
                httpClient.Timeout = TimeSpan.FromMinutes(4);
            })
            .AddHttpMessageHandler<LoggingHandler>()
            .AddHttpMessageHandler<ExceptionHandler>()
            .AddHttpMessageHandler<RetryHandler>();
        }

        private static void AddIOfficesAPIService(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
            var settings = new RefitSettings() { ContentSerializer = new SystemTextJsonContentSerializer(jsonOptions) };
            services.AddRefitClient<IOfficesAPIService>(settings).ConfigureHttpClient((serviceProvider, httpClient) => {

                var settings = serviceProvider.GetRequiredService<IOptions<CRMSettings>>().Value;

                httpClient.BaseAddress = new Uri(settings.Entrypoint);
                httpClient.DefaultRequestHeaders.Add("X-Auth-Token", settings.ApiKey);
                httpClient.Timeout = TimeSpan.FromMinutes(4);
            })
            .AddHttpMessageHandler<LoggingHandler>()
            .AddHttpMessageHandler<ExceptionHandler>()
            .AddHttpMessageHandler<RetryHandler>();
        }    


        private static void AddIPaymentsAPIService(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
            var settings = new RefitSettings() { ContentSerializer = new SystemTextJsonContentSerializer(jsonOptions) };
            services.AddRefitClient<IPaymentsAPIService>(settings).ConfigureHttpClient((serviceProvider, httpClient) => {

                var settings = serviceProvider.GetRequiredService<IOptions<CRMSettings>>().Value;

                httpClient.BaseAddress = new Uri(settings.Entrypoint);
                httpClient.DefaultRequestHeaders.Add("X-Auth-Token", settings.ApiKey);
                httpClient.Timeout = TimeSpan.FromMinutes(4);
            })
            .AddHttpMessageHandler<LoggingHandler>()
            .AddHttpMessageHandler<ExceptionHandler>()
            .AddHttpMessageHandler<RetryHandler>();
        }

        private static void AddIProductsAPIService(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
            var settings = new RefitSettings() { ContentSerializer = new SystemTextJsonContentSerializer(jsonOptions) };
            services.AddRefitClient<IProductsAPIService>(settings).ConfigureHttpClient((serviceProvider, httpClient) => {

                var settings = serviceProvider.GetRequiredService<IOptions<CRMSettings>>().Value;

                httpClient.BaseAddress = new Uri(settings.Entrypoint);
                httpClient.DefaultRequestHeaders.Add("X-Auth-Token", settings.ApiKey);
                httpClient.Timeout = TimeSpan.FromMinutes(4);
            })
            .AddHttpMessageHandler<LoggingHandler>()
            .AddHttpMessageHandler<ExceptionHandler>()
            .AddHttpMessageHandler<RetryHandler>();
        }

        private static void AddISourcesAPIService(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
            var settings = new RefitSettings() { ContentSerializer = new SystemTextJsonContentSerializer(jsonOptions) };
            services.AddRefitClient<ISourcesAPIService>(settings).ConfigureHttpClient((serviceProvider, httpClient) => {

                var settings = serviceProvider.GetRequiredService<IOptions<CRMSettings>>().Value;

                httpClient.BaseAddress = new Uri(settings.Entrypoint);
                httpClient.DefaultRequestHeaders.Add("X-Auth-Token", settings.ApiKey);
                httpClient.Timeout = TimeSpan.FromMinutes(4);
            })
            .AddHttpMessageHandler<LoggingHandler>()
            .AddHttpMessageHandler<ExceptionHandler>()
            .AddHttpMessageHandler<RetryHandler>();
        }

        private static void AddITasksAPIService(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
            var settings = new RefitSettings() { ContentSerializer = new SystemTextJsonContentSerializer(jsonOptions) };
            services.AddRefitClient<ITasksAPIService>(settings).ConfigureHttpClient((serviceProvider, httpClient) => {

                var settings = serviceProvider.GetRequiredService<IOptions<CRMSettings>>().Value;

                httpClient.BaseAddress = new Uri(settings.Entrypoint);
                httpClient.DefaultRequestHeaders.Add("X-Auth-Token", settings.ApiKey);
                httpClient.Timeout = TimeSpan.FromMinutes(4);
            })
            .AddHttpMessageHandler<LoggingHandler>()
            .AddHttpMessageHandler<ExceptionHandler>()
            .AddHttpMessageHandler<RetryHandler>();
        }

        private static void AddIUsersAPIService(this IServiceCollection services)
        {
            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
            var settings = new RefitSettings() { ContentSerializer = new SystemTextJsonContentSerializer(jsonOptions) };
            services.AddRefitClient<IUsersAPIService>(settings).ConfigureHttpClient((serviceProvider, httpClient) => {

                var settings = serviceProvider.GetRequiredService<IOptions<CRMSettings>>().Value;

                httpClient.BaseAddress = new Uri(settings.Entrypoint);
                httpClient.DefaultRequestHeaders.Add("X-Auth-Token", settings.ApiKey);
                httpClient.Timeout = TimeSpan.FromMinutes(4);
            })
            .AddHttpMessageHandler<LoggingHandler>()
            .AddHttpMessageHandler<ExceptionHandler>()
            .AddHttpMessageHandler<RetryHandler>();
        }
    }
}
