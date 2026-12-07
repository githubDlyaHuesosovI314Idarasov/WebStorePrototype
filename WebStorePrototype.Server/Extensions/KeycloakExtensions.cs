using MassTransit.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Polly;
using Refit;
using System.Runtime.CompilerServices;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Services.API.CRM;
using WebStorePrototype.Server.Services.API.Keycloak;
using WebStorePrototype.Server.Services.Base;
using WebStorePrototype.Server.Services.Handlers;
using WebStorePrototype.Server.Services.Keycloak;

namespace WebStorePrototype.Server.Extensions
{
    public static class KeycloakExtensions
    {
        public static void AddKeycloakAPIServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<KeycloakConfiguration>(configuration.GetSection("Keycloak"));
            services.AddKeycloakAuth(configuration);
           
            services.AddSingleton<KeycloakTokenProvider>();
            services.AddTransient<IKeycloakUserService, KeycloakUserService>();
            services.AddTransient<IKeycloakPasswordService, KeycloakPasswordService>();
            services.AddTransient<IKeycloakEmailService, KeycloakEmailService>();
            services.AddTransient<IKeycloakPhoneService, KeycloakPhoneNumberService>();
            services.AddScoped<KeycloakAuthHandler>(); 
            services.AddIKeycloakAdminAPI();
            services.AddIKeycloakTokenAPI();
            services.AddIKeycloakPasswordAPI();
            services.AddIKeycloakEmailAPI();
            services.AddIKeycloakPhoneAPI();
        }

        private static void AddKeycloakAuth(this IServiceCollection services, IConfiguration configuration)
        {
            var settings = configuration.GetSection("Keycloak").Get<KeycloakConfiguration>() ?? throw new InvalidOperationException("Keycloak section is missing");
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
               .AddJwtBearer(options =>
               {
                   options.MapInboundClaims = false;
                   options.Audience = settings.Audience; // account
                   options.MetadataAddress = settings.MetadataAddress; // http://keycloak:8080/realms/WebMarketplaceRealm/.well-known/openid-configuration
                   options.RequireHttpsMetadata = false;
                   options.TokenValidationParameters = new TokenValidationParameters
                   {
                       ValidateIssuer = true,
                       ValidAudiences = [$"{settings.Audience}", "web-api", "postman-test", "angluar-client"], // account
                       ValidIssuer = settings.Issuer, // http://keycloak:8080/realms/WebMarketplaceRealm
                       /*
                       ValidateAudience = true,
                       ValidAudience = settings.Audience,
                       ValidateLifetime = true,
                        */
                   };
               });
            
        }
        private static void AddIKeycloakPasswordAPI(this IServiceCollection services)
        {
            services.AddRefitClient<IKeycloakPasswordAPI>().ConfigureHttpClient((serviceProvider, httpClient) =>
            {
                var settings = serviceProvider.GetRequiredService<IOptions<KeycloakConfiguration>>().Value;
                httpClient.BaseAddress = new Uri(settings.BaseUrl);
                httpClient.Timeout = TimeSpan.FromSeconds(30);
            });
        }
        private static void AddIKeycloakEmailAPI(this IServiceCollection services)
        {
            services.AddRefitClient<IKeycloakEmailAPI>().ConfigureHttpClient((serviceProvider, httpClient) =>
            {
                var settings = serviceProvider.GetRequiredService<IOptions<KeycloakConfiguration>>().Value;
                httpClient.BaseAddress = new Uri(settings.BaseUrl);
                httpClient.Timeout = TimeSpan.FromSeconds(30);
            });
        }

        private static void AddIKeycloakTokenAPI(this IServiceCollection services)
        {
            services.AddRefitClient<IKeycloakTokenAPI>().ConfigureHttpClient((serviceProvider, httpClient) =>
            {
                var settings = serviceProvider.GetRequiredService<IOptions<KeycloakConfiguration>>().Value;
                httpClient.BaseAddress = new Uri(settings.BaseUrl);
                httpClient.Timeout = TimeSpan.FromSeconds(30);
            });
        }


        private static void AddIKeycloakPhoneAPI(this IServiceCollection services)
        {
            services.AddRefitClient<IKeycloakPhoneAPI>()
                .ConfigureHttpClient((serviceProvider, httpClient) =>
                {
                    var settings = serviceProvider.GetRequiredService<IOptions<KeycloakConfiguration>>().Value;
                    httpClient.BaseAddress = new Uri(settings.BaseUrl);
                    httpClient.Timeout = TimeSpan.FromSeconds(30);
                })
                .AddHttpMessageHandler<KeycloakAuthHandler>()
                .AddStandardResilienceHandler(options =>
                {
                    // Changing a phone number is not idempotent: only timeouts and a circuit breaker,
                    // no automatic retries. The retry strategy stays registered (its options are
                    // validated) but never handles a failure.
                    options.Retry.ShouldHandle = _ => PredicateResult.False();
                    options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(30);
                    options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(10);
                });
        }


        private static void AddIKeycloakAdminAPI(this IServiceCollection services)
        {
            services.AddRefitClient<IKeycloakAdminAPI>().ConfigureHttpClient((serviceProvider, httpClient) =>
            {
                var settings = serviceProvider.GetRequiredService<IOptions<KeycloakConfiguration>>().Value;
                httpClient.BaseAddress = new Uri(settings.BaseUrl);
                httpClient.Timeout = TimeSpan.FromMinutes(2);
            }).AddHttpMessageHandler<KeycloakAuthHandler>();
        }

    }
}
