using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using WebStorePrototype.Server.Models.Settings;
using WebStorePrototype.Server.Services;
using WebStorePrototype.Server.Services.Base;
using WebStorePrototype.Server.Services.Base.Publishers;
using WebStorePrototype.Server.Services.Gateways;
using WebStorePrototype.Server.Services.RabbitMQ.Publishers;

namespace WebStorePrototype.Server.Extensions
{
    public static class VerificationExtensions
    {
        public static void AddVerificationServices(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
        {
            services.AddOptions<VerificationOptions>()
                .Bind(configuration.GetSection("Verification"))
                .Validate(o => !String.IsNullOrWhiteSpace(o.HmacKey), "Verification:HmacKey is required.")
                .Validate(o => o.CodeTtl > TimeSpan.Zero && o.CodeTtl <= TimeSpan.FromMinutes(30), "Verification:CodeTtl must be between 1 minute and 30 minutes.")
                .Validate(o => o.ResendCooldown >= TimeSpan.FromSeconds(60), "Verification:ResendCooldown must be at least 60 seconds.")
                .Validate(o => o.MaxAttempts is > 0 and <= 10, "Verification:MaxAttempts must be between 1 and 10.")
                .Validate(o => o.MaxSendsPerDayUser > 0 && o.MaxSendsPerDayTarget > 0, "Verification daily limits must be positive.")
                .ValidateOnStart();

            if (environment.IsDevelopment())
            {
                // Local runs without User Secrets keep working: the ephemeral key below is fine
                // for development, but pending codes are invalidated by every restart.
                services.PostConfigure<VerificationOptions>(options =>
                {
                    if (String.IsNullOrWhiteSpace(options.HmacKey))
                    {
                        options.HmacKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
                    }
                });
            }

            services.AddOptions<PhoneOptions>()
                .Bind(configuration.GetSection("PhoneOptions"))
                .Validate(o => o.AllowedRegions.Length > 0 && o.AllowedRegions.All(r => r.Length == 2), "PhoneOptions:AllowedRegions must contain ISO 3166-1 alpha-2 region codes.")
                .ValidateOnStart();

            services.AddOptions<EmailOptions>()
                .Bind(configuration.GetSection("Email"))
                .Validate(o => o.TimeoutSeconds is > 0 and <= 120, "Email:TimeoutSeconds must be between 1 and 120.")
                .ValidateOnStart();

            services.AddSingleton<IVerificationService, RedisVerificationService>();
            services.AddScoped<INotificationPublisher, MasstransitNotificationPublisher>();

            services.AddHttpClient("email", (serviceProvider, client) =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<EmailOptions>>().Value;
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            });

            if (!environment.IsDevelopment())
            {
                // A real SMS provider has not been selected yet. Never fall back to a stub
                // outside Development: a missing gateway must fail the start-up.
                throw new InvalidOperationException("No SMS gateway is configured. Implement ISmsGateway before running outside Development.");
            }

            services.AddSingleton<ISmsGateway, FakeSmsGateway>();
            services.AddSingleton<IEmailGateway>(serviceProvider =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<EmailOptions>>().Value;
                return String.IsNullOrWhiteSpace(options.Endpoint)
                    ? ActivatorUtilities.CreateInstance<FakeEmailGateway>(serviceProvider)
                    : ActivatorUtilities.CreateInstance<HttpEmailGateway>(serviceProvider);
            });
        }
    }
}
