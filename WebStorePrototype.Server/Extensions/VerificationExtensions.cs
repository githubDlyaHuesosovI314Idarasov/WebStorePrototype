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
                .Validate(o => String.IsNullOrWhiteSpace(o.BrevoApiKey) || !String.IsNullOrWhiteSpace(o.From), "Email:From is required when Email:BrevoApiKey is set.")
                .ValidateOnStart();

            services.AddOptions<SmsOptions>()
                .Bind(configuration.GetSection("Sms"))
                .Validate(o => o.TimeoutSeconds is > 0 and <= 120, "Sms:TimeoutSeconds must be between 1 and 120.")
                .ValidateOnStart();

            services.AddSingleton<IVerificationService, RedisVerificationService>();
            services.AddScoped<INotificationPublisher, MasstransitNotificationPublisher>();

            services.AddHttpClient("email", (serviceProvider, client) =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<EmailOptions>>().Value;
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            });

            services.AddHttpClient("brevo", (serviceProvider, client) =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<EmailOptions>>().Value;
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            });

            services.AddHttpClient("twilio", (serviceProvider, client) =>
            {
                var options = serviceProvider.GetRequiredService<IOptions<SmsOptions>>().Value;
                client.BaseAddress = new Uri(String.IsNullOrWhiteSpace(options.BaseUrl)
                    ? "https://api.twilio.com"
                    : options.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            });

            var emailOptions = configuration.GetSection("Email").Get<EmailOptions>() ?? new EmailOptions();
            var smsOptions = configuration.GetSection("Sms").Get<SmsOptions>() ?? new SmsOptions();

            AddEmailGateway(services, emailOptions, environment);
            AddSmsGateway(services, smsOptions, environment);
        }

        private static void AddEmailGateway(IServiceCollection services, EmailOptions options, IHostEnvironment environment)
        {
            var mode = ResolveEmailMode(options, environment);

            switch (mode)
            {
                case EmailOptions.FakeMode:
                    services.AddSingleton<IEmailGateway, FakeEmailGateway>();
                    break;

                case EmailOptions.HttpMode:
                    RequireHttpEndpoint(options);
                    services.AddSingleton<IEmailGateway, HttpEmailGateway>();
                    break;

                case EmailOptions.HttpWithOutboxMode:
                    RequireHttpEndpoint(options);
                    services.AddSingleton<FakeEmailGateway>();
                    services.AddSingleton<HttpEmailGateway>();
                    services.AddSingleton<IEmailGateway>(sp => new CompositeEmailGateway(
                        sp.GetRequiredService<HttpEmailGateway>(),
                        sp.GetRequiredService<FakeEmailGateway>(),
                        sp.GetRequiredService<ILogger<CompositeEmailGateway>>()));
                    break;

                case EmailOptions.BrevoMode:
                    RequireBrevo(options);
                    services.AddSingleton<IEmailGateway, BrevoEmailGateway>();
                    break;

                case EmailOptions.BrevoWithOutboxMode:
                    RequireBrevo(options);
                    services.AddSingleton<FakeEmailGateway>();
                    services.AddSingleton<BrevoEmailGateway>();
                    services.AddSingleton<IEmailGateway>(sp => new CompositeEmailGateway(
                        sp.GetRequiredService<BrevoEmailGateway>(),
                        sp.GetRequiredService<FakeEmailGateway>(),
                        sp.GetRequiredService<ILogger<CompositeEmailGateway>>()));
                    break;

                default:
                    throw new InvalidOperationException($"Unknown Email:Mode '{mode}'.");
            }
        }

        private static String ResolveEmailMode(EmailOptions options, IHostEnvironment environment)
        {
            var value = options.Mode?.Trim();
            if (!String.IsNullOrEmpty(value))
            {
                if (value.Equals(EmailOptions.FakeMode, StringComparison.OrdinalIgnoreCase))
                {
                    if (!environment.IsDevelopment())
                    {
                        throw new InvalidOperationException("Email:Mode=Fake is development-only.");
                    }

                    return EmailOptions.FakeMode;
                }

                if (value.Equals(EmailOptions.HttpMode, StringComparison.OrdinalIgnoreCase))
                {
                    return EmailOptions.HttpMode;
                }

                if (value.Equals(EmailOptions.HttpWithOutboxMode, StringComparison.OrdinalIgnoreCase))
                {
                    if (!environment.IsDevelopment())
                    {
                        throw new InvalidOperationException("Email:Mode=HttpWithOutbox is development-only.");
                    }

                    return EmailOptions.HttpWithOutboxMode;
                }

                if (value.Equals(EmailOptions.BrevoMode, StringComparison.OrdinalIgnoreCase))
                {
                    return EmailOptions.BrevoMode;
                }

                if (value.Equals(EmailOptions.BrevoWithOutboxMode, StringComparison.OrdinalIgnoreCase))
                {
                    if (!environment.IsDevelopment())
                    {
                        throw new InvalidOperationException("Email:Mode=BrevoWithOutbox is development-only.");
                    }

                    return EmailOptions.BrevoWithOutboxMode;
                }

                throw new InvalidOperationException($"Unknown Email:Mode '{value}'.");
            }

            // Explicit HTTP endpoint wins over Brevo, because it is the more specific integration.
            if (options.HasHttpEndpoint)
            {
                return environment.IsDevelopment() ? EmailOptions.HttpWithOutboxMode : EmailOptions.HttpMode;
            }

            if (options.HasBrevoCredentials)
            {
                return environment.IsDevelopment() ? EmailOptions.BrevoWithOutboxMode : EmailOptions.BrevoMode;
            }

            if (environment.IsDevelopment())
            {
                return EmailOptions.FakeMode;
            }

            throw new InvalidOperationException(
                "Email requires either Email:Endpoint or Email:BrevoApiKey outside Development.");
        }

        private static void AddSmsGateway(IServiceCollection services, SmsOptions options, IHostEnvironment environment)
        {
            var mode = ResolveMode(options.Mode, environment, options.HasTwilioCredentials,
                SmsOptions.FakeMode, SmsOptions.TwilioMode, SmsOptions.TwilioWithOutboxMode, "Sms");

            switch (mode)
            {
                case SmsOptions.FakeMode:
                    services.AddSingleton<ISmsGateway, FakeSmsGateway>();
                    break;

                case SmsOptions.TwilioMode:
                    RequireTwilio(options);
                    services.AddSingleton<ISmsGateway, TwilioSmsGateway>();
                    break;

                case SmsOptions.TwilioWithOutboxMode:
                    RequireTwilio(options);
                    services.AddSingleton<FakeSmsGateway>();
                    services.AddSingleton<TwilioSmsGateway>();
                    services.AddSingleton<ISmsGateway, CompositeSmsGateway>();
                    break;

                default:
                    throw new InvalidOperationException($"Unknown Sms:Mode '{mode}'.");
            }
        }

        private static String ResolveMode(String? configured, IHostEnvironment environment, Boolean hasRealConfiguration,
            String fakeMode, String realMode, String realWithOutboxMode, String section)
        {
            var value = configured?.Trim();
            if (!String.IsNullOrEmpty(value))
            {
                if (value.Equals(fakeMode, StringComparison.OrdinalIgnoreCase))
                {
                    if (!environment.IsDevelopment())
                    {
                        throw new InvalidOperationException($"{section}:Mode={fakeMode} is development-only.");
                    }

                    return fakeMode;
                }

                if (value.Equals(realMode, StringComparison.OrdinalIgnoreCase))
                {
                    return realMode;
                }

                if (value.Equals(realWithOutboxMode, StringComparison.OrdinalIgnoreCase))
                {
                    if (!environment.IsDevelopment())
                    {
                        throw new InvalidOperationException($"{section}:Mode={realWithOutboxMode} is development-only.");
                    }

                    return realWithOutboxMode;
                }

                throw new InvalidOperationException($"Unknown {section}:Mode '{value}'.");
            }

            if (environment.IsDevelopment())
            {
                return hasRealConfiguration ? realWithOutboxMode : fakeMode;
            }

            return realMode;
        }

        private static void RequireHttpEndpoint(EmailOptions options)
        {
            if (!options.HasHttpEndpoint ||
                !Uri.TryCreate(options.Endpoint, UriKind.Absolute, out _))
            {
                throw new InvalidOperationException("Email:Endpoint must be an absolute URL when Email:Mode uses HTTP.");
            }
        }

        private static void RequireBrevo(EmailOptions options)
        {
            if (!options.HasBrevoCredentials)
            {
                throw new InvalidOperationException("Email:Mode requires Email:BrevoApiKey and Email:From.");
            }

            if (!options.From.Contains('@'))
            {
                throw new InvalidOperationException("Email:From must be an email address for the Brevo gateway.");
            }

            if (!Uri.TryCreate(options.BrevoBaseUrl ?? "https://api.brevo.com", UriKind.Absolute, out _))
            {
                throw new InvalidOperationException("Email:BrevoBaseUrl must be an absolute URL.");
            }
        }

        private static void RequireTwilio(SmsOptions options)
        {
            if (!options.HasTwilioCredentials)
            {
                throw new InvalidOperationException("Sms:Mode requires Sms:AccountSid, Sms:AuthToken and Sms:FromNumber.");
            }

            if (!options.FromNumber!.StartsWith('+'))
            {
                throw new InvalidOperationException("Sms:FromNumber must be in E.164 format (starting with '+').");
            }

            if (!Uri.TryCreate(options.BaseUrl ?? "https://api.twilio.com", UriKind.Absolute, out _))
            {
                throw new InvalidOperationException("Sms:BaseUrl must be an absolute URL.");
            }
        }
    }
}
