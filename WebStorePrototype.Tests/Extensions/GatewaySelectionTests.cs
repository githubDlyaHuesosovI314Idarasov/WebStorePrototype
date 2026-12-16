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

        private static Dictionary<String, String?> EmailCredentials() => new()
        {
            ["Email:ApiKey"] = "xkeysib-test",
            ["Email:From"] = "WebStore <no-reply@example.com>"
        };

        private static Dictionary<String, String?> SmsCredentials()
        {
            var settings = EmailCredentials();
            settings["Sms:AccountSid"] = "ACtest";
            settings["Sms:AuthToken"] = "token";
            settings["Sms:FromNumber"] = "+12025550123";
            return settings;
        }

        private static Dictionary<String, String?> SmsOnly() => new()
        {
            ["Sms:AccountSid"] = "ACtest",
            ["Sms:AuthToken"] = "token",
            ["Sms:FromNumber"] = "+12025550123"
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
            using var provider = BuildProvider(Configuration(EmailCredentials()), Environments.Development);

            Assert.Equal("FakeSmsGateway", provider.GetRequiredService<ISmsGateway>().GetType().Name);
        }

        [Fact]
        public void Development_WithTwilio_UsesOutboxAndTwilio()
        {
            using var provider = BuildProvider(Configuration(SmsCredentials()), Environments.Development);

            Assert.Equal("CompositeSmsGateway", provider.GetRequiredService<ISmsGateway>().GetType().Name);
        }

        [Fact]
        public void Production_WithTwilio_UsesTwilioOnly()
        {
            using var provider = BuildProvider(Configuration(SmsCredentials()), Environments.Production);

            Assert.Equal("TwilioSmsGateway", provider.GetRequiredService<ISmsGateway>().GetType().Name);
        }

        [Fact]
        public void Production_WithoutTwilio_FailsClosed()
        {
            var exception = Assert.Throws<InvalidOperationException>(
                () => BuildProvider(Configuration(EmailCredentials()), Environments.Production));

            Assert.Contains("Sms:Mode requires", exception.Message);
        }

        [Fact]
        public void Production_RejectsFakeSms()
        {
            var settings = SmsCredentials();
            settings["Sms:Mode"] = "Fake";

            var exception = Assert.Throws<InvalidOperationException>(
                () => BuildProvider(Configuration(settings), Environments.Production));

            Assert.Contains("development-only", exception.Message);
        }

        [Fact]
        public void Development_SendsThroughBrevoAndKeepsAnOutboxCopy()
        {
            using var provider = BuildProvider(Configuration(EmailCredentials()), Environments.Development);

            Assert.Equal("CompositeEmailGateway", provider.GetRequiredService<IEmailGateway>().GetType().Name);
        }

        [Fact]
        public void Production_SendsThroughBrevoOnly()
        {
            using var provider = BuildProvider(Configuration(SmsCredentials()), Environments.Production);

            Assert.Equal("BrevoEmailGateway", provider.GetRequiredService<IEmailGateway>().GetType().Name);
        }

        [Fact]
        public void Development_WithoutEmailCredentials_FallsBackToOutbox()
        {
            using var provider = BuildProvider(Configuration(SmsOnly()), Environments.Development);

            Assert.Equal("FakeEmailGateway", provider.GetRequiredService<IEmailGateway>().GetType().Name);
        }

        [Fact]
        public void Development_ExplicitFake_NeverSends()
        {
            var settings = EmailCredentials();
            settings["Email:Mode"] = "Fake";

            using var provider = BuildProvider(Configuration(settings), Environments.Development);

            Assert.Equal("FakeEmailGateway", provider.GetRequiredService<IEmailGateway>().GetType().Name);
        }

        [Fact]
        public void Production_WithoutEmailCredentials_FailsClosed()
        {
            var exception = Assert.Throws<InvalidOperationException>(
                () => BuildProvider(Configuration(SmsOnly()), Environments.Production));

            Assert.Contains("Email:ApiKey", exception.Message);
        }

        [Fact]
        public void Production_RejectsIncompleteSender()
        {
            var settings = EmailCredentials();
            settings["Email:From"] = "no-reply";

            var exception = Assert.Throws<InvalidOperationException>(
                () => BuildProvider(Configuration(settings), Environments.Production));

            Assert.Contains("Email:ApiKey", exception.Message);
        }

        [Fact]
        public void Production_RejectsFakeEmail()
        {
            var settings = SmsCredentials();
            settings["Email:Mode"] = "Fake";

            var exception = Assert.Throws<InvalidOperationException>(
                () => BuildProvider(Configuration(settings), Environments.Production));

            Assert.Contains("development-only", exception.Message);
        }
    }
}
