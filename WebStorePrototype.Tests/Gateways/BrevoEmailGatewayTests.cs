using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net;
using System.Text;
using System.Text.Json;
using WebStorePrototype.Server.Extensions;
using WebStorePrototype.Server.Services.Base;
using WebStorePrototype.Tests.Support;
using Xunit;

namespace WebStorePrototype.Tests.Gateways
{
    public class BrevoEmailGatewayTests
    {
        [Fact]
        public async Task SendsPostWithApiKeyHeaderAndBrevoJson()
        {
            var handler = new CapturingHandler();

            using var provider = BuildProvider(handler, new Dictionary<String, String?>
            {
                ["Email:ApiKey"] = "xkeysib-test",
                ["Email:From"] = "WebStore <no-reply@example.com>"
            });
            var gateway = provider.GetRequiredService<IEmailGateway>();

            await gateway.SendAsync("user@example.com", "Subject", "Body", CancellationToken.None);

            Assert.Equal(HttpMethod.Post, handler.Method);
            Assert.Equal("https://api.brevo.com/v3/smtp/email", handler.RequestUri?.ToString());
            Assert.Equal("xkeysib-test", handler.ApiKey);
            Assert.Contains("application/json", handler.Accept);

            using var json = JsonDocument.Parse(handler.Body!);
            var root = json.RootElement;
            Assert.Equal("no-reply@example.com", root.GetProperty("sender").GetProperty("email").GetString());
            Assert.Equal("WebStore", root.GetProperty("sender").GetProperty("name").GetString());
            Assert.Equal("user@example.com", root.GetProperty("to")[0].GetProperty("email").GetString());
            Assert.Equal("Subject", root.GetProperty("subject").GetString());
            Assert.Equal("Body", root.GetProperty("textContent").GetString());
        }

        [Fact]
        public async Task BareFrom_UsesConfiguredDisplayName()
        {
            var handler = new CapturingHandler();

            using var provider = BuildProvider(handler, new Dictionary<String, String?>
            {
                ["Email:ApiKey"] = "xkeysib-test",
                ["Email:From"] = "no-reply@example.com",
                ["Email:FromName"] = "WebStore"
            });

            await provider.GetRequiredService<IEmailGateway>()
                .SendAsync("user@example.com", "Subject", "Body", CancellationToken.None);

            using var json = JsonDocument.Parse(handler.Body!);
            var sender = json.RootElement.GetProperty("sender");
            Assert.Equal("no-reply@example.com", sender.GetProperty("email").GetString());
            Assert.Equal("WebStore", sender.GetProperty("name").GetString());
        }

        [Fact]
        public async Task BareFrom_WithoutDisplayName_OmitsNameField()
        {
            var handler = new CapturingHandler();

            using var provider = BuildProvider(handler, new Dictionary<String, String?>
            {
                ["Email:ApiKey"] = "xkeysib-test",
                ["Email:From"] = "no-reply@example.com"
            });

            await provider.GetRequiredService<IEmailGateway>()
                .SendAsync("user@example.com", "Subject", "Body", CancellationToken.None);

            using var json = JsonDocument.Parse(handler.Body!);
            Assert.False(json.RootElement.GetProperty("sender").TryGetProperty("name", out _));
        }

        [Fact]
        public async Task NonSuccessStatus_IsReportedAsFailure()
        {
            var handler = new CapturingHandler(HttpStatusCode.Unauthorized);

            using var provider = BuildProvider(handler, new Dictionary<String, String?>
            {
                ["Email:ApiKey"] = "xkeysib-test",
                ["Email:From"] = "no-reply@example.com"
            });
            var gateway = provider.GetRequiredService<IEmailGateway>();

            await Assert.ThrowsAsync<HttpRequestException>(
                () => gateway.SendAsync("user@example.com", "Subject", "Body", CancellationToken.None));
        }

        private static ServiceProvider BuildProvider(HttpMessageHandler handler, Dictionary<String, String?> settings)
        {
            // Production keeps the gateway free of the development outbox wrapper,
            // so the test asserts exactly the request that Brevo receives.
            settings["Sms:AccountSid"] = "ACtest";
            settings["Sms:AuthToken"] = "token";
            settings["Sms:FromNumber"] = "+12025550123";

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddVerificationServices(
                new ConfigurationBuilder().AddInMemoryCollection(settings).Build(),
                new FakeHostEnvironment { EnvironmentName = Environments.Production });
            services.AddSingleton<IHttpClientFactory>(new StubHttpClientFactory(handler));

            return services.BuildServiceProvider();
        }

        private sealed class StubHttpClientFactory(HttpMessageHandler handler) : IHttpClientFactory
        {
            public HttpClient CreateClient(String name) => new(handler, disposeHandler: false);
        }

        private sealed class CapturingHandler(HttpStatusCode statusCode = HttpStatusCode.Created) : HttpMessageHandler
        {
            public HttpMethod? Method { get; private set; }
            public Uri? RequestUri { get; private set; }
            public String? ApiKey { get; private set; }
            public String Accept { get; private set; } = String.Empty;
            public String? Body { get; private set; }

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Method = request.Method;
                RequestUri = request.RequestUri;
                ApiKey = request.Headers.TryGetValues("api-key", out var values) ? values.FirstOrDefault() : null;
                Accept = String.Join(",", request.Headers.Accept.Select(a => a.MediaType));
                Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);

                return new HttpResponseMessage(statusCode)
                {
                    Content = new StringContent("{\"messageId\":\"test\"}", Encoding.UTF8, "application/json")
                };
            }
        }
    }
}
