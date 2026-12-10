using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WebStorePrototype.Server.Extensions;
using WebStorePrototype.Server.Services.Base;
using WebStorePrototype.Tests.Support;
using Xunit;

namespace WebStorePrototype.Tests.Extensions
{
    public class GatewaySelectionTests
    {
        private static IConfiguration Configuration(Dictionary<String, String?> values)
            => new ConfigurationBuilder().AddInMemoryCollection(values).Build();

        private static Dictionary<String, String?> SmsCredentials() => new()
        {
            ["Sms:AccountSid"] = "ACtest",
            ["Sms:AuthToken"] = "token",
            ["Sms:FromNumber"] = "+12025550123"
        };

        private static Dictionary<String, String?> TwilioCredentials()
        {
            var settings = SmsCredentials();
            settings["Email:Endpoint"] = "https://mail.example.com/api/send";
            return settings;
        }

        private static Dictionary<String, String?> BrevoCredentials() => new()
        {
            ["Email:BrevoApiKey"] = "xkeysib-test",
            ["Email:From"] = "WebStore <no-reply@example.com>"
        };

        private static ServiceProvider BuildProvider(IConfiguration configuration, String environment)
        {
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddVerificationServices(configuration, new FakeHostEnvironment { EnvironmentName = environment });
            return services.BuildServiceProvider();
        }

        [Fact]
        public void Development_WithoutTwilio_FallsBackToOutbox()
        {
            using var provider = BuildProvider(Configuration(new()), Environments.Development);

            Assert.Equal("FakeSmsGateway", provider.GetRequiredService<ISmsGateway>().GetType().Name);
        }

        [Fact]
        public void Development_WithTwilio_UsesOutboxAndTwilio()
        {
            using var provider = BuildProvider(Configuration(TwilioCredentials()), Environments.Development);

            Assert.Equal("CompositeSmsGateway", provider.GetRequiredService<ISmsGateway>().GetType().Name);
        }

        [Fact]
        public void Production_WithTwilio_UsesTwilioOnly()
        {
            using var provider = BuildProvider(Configuration(TwilioCredentials()), Environments.Production);

            Assert.Equal("TwilioSmsGateway", provider.GetRequiredService<ISmsGateway>().GetType().Name);
        }

        [Fact]
        public void Production_WithoutTwilio_FailsClosed()
        {
            var exception = Assert.Throws<InvalidOperationException>(() => BuildProvider(
                Configuration(new() { ["Email:Endpoint"] = "https://mail.example.com/api/send" }),
                Environments.Production));

            Assert.Contains("Sms:Mode requires", exception.Message);
        }

        [Fact]
        public void Production_RejectsFakeSms()
        {
            var settings = TwilioCredentials();
            settings["Sms:Mode"] = "Fake";

            var exception = Assert.Throws<InvalidOperationException>(
                () => BuildProvider(Configuration(settings), Environments.Production));

            Assert.Contains("development-only", exception.Message);
        }

        [Fact]
        public void Email_UsesOutboxWithoutEndpoint_AndHttpWithEndpoint()
        {
            using var devOutbox = BuildProvider(Configuration(new()), Environments.Development);
            Assert.Equal("FakeEmailGateway", devOutbox.GetRequiredService<IEmailGateway>().GetType().Name);

            using var devComposite = BuildProvider(
                Configuration(new() { ["Email:Endpoint"] = "https://mail.example.com/api/send" }),
                Environments.Development);
            Assert.Equal("CompositeEmailGateway", devComposite.GetRequiredService<IEmailGateway>().GetType().Name);

            using var production = BuildProvider(
                Configuration(TwilioCredentials()),
                Environments.Production);
            Assert.Equal("HttpEmailGateway", production.GetRequiredService<IEmailGateway>().GetType().Name);
        }

        [Fact]
        public void Development_WithBrevo_UsesOutboxAndBrevo()
        {
            using var provider = BuildProvider(Configuration(BrevoCredentials()), Environments.Development);

            Assert.Equal("CompositeEmailGateway", provider.GetRequiredService<IEmailGateway>().GetType().Name);
        }

        [Fact]
        public void Production_WithBrevo_UsesBrevoOnly()
        {
            var settings = SmsCredentials();
            foreach (var pair in BrevoCredentials())
            {
                settings[pair.Key] = pair.Value;
            }

            using var provider = BuildProvider(Configuration(settings), Environments.Production);

            Assert.Equal("BrevoEmailGateway", provider.GetRequiredService<IEmailGateway>().GetType().Name);
        }

        [Fact]
        public void Production_WithoutAnyEmailProvider_FailsClosed()
        {
            var exception = Assert.Throws<InvalidOperationException>(
                () => BuildProvider(Configuration(SmsCredentials()), Environments.Production));

            Assert.Contains("Email:Endpoint or Email:BrevoApiKey", exception.Message);
        }

        [Fact]
        public void Production_RejectsBrevoWithOutbox()
        {
            var settings = SmsCredentials();
            foreach (var pair in BrevoCredentials())
            {
                settings[pair.Key] = pair.Value;
            }
            settings["Email:Mode"] = "BrevoWithOutbox";

            var exception = Assert.Throws<InvalidOperationException>(
                () => BuildProvider(Configuration(settings), Environments.Production));

            Assert.Contains("development-only", exception.Message);
        }
    }
}
