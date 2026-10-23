using MassTransit.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Refit;
using System.Runtime.CompilerServices;
using WebStorePrototype.Server.Models.Keycloak;
using WebStorePrototype.Server.Services.API.CRM;
using WebStorePrototype.Server.Services.API.Keycloak;
using WebStorePrototype.Server.Services.Handlers;
using WebStorePrototype.Server.Services.Keycloak;

namespace WebStorePrototype.Server.Extensions
{
    public static class KeycloakExtensions
    {
        public static void AddKeycloakAPIServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<KeycloakConfiguration>(configuration.GetSection("Keycloak"));
            services.AddKeycloakAuth();
            services.AddSingleton<KeycloakTokenProvider>();
            services.AddTransient<KeycloakUserService>();
            services.AddIKeycloakAdminAPI();
        }

        private static void AddKeycloakAuth(this IServiceCollection services)
        {
            var serviceProvider = services.BuildServiceProvider();
            var settings = serviceProvider.GetRequiredService<IOptions<KeycloakConfiguration>>().Value;

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
               .AddJwtBearer(options =>
               {
                   options.Authority = $"{settings.BaseUrl}/realms/{settings.Realm}";
                   options.Audience = settings.ClientId;
                   options.RequireHttpsMetadata = false;
                   options.TokenValidationParameters = new TokenValidationParameters
                   {
                       ValidateIssuer = true,
                       ValidIssuer = $"{settings.BaseUrl}/realms/{settings.Realm}",
                       ValidateAudience = true,
                       ValidAudience = settings.ClientId,
                       ValidateLifetime = true,
                   };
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
