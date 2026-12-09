using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using WebStorePrototype.Server.Extensions;
using WebStorePrototype.Server.Services.Base;
using WebStorePrototype.Tests.Support;
using Xunit;

namespace WebStorePrototype.Tests.Gateways
{
    public class ResendEmailGatewayTests
    {
        [Fact]
        public async Task SendsPostWithBearerTokenAndCamelCaseJson()
        {
            var handler = new CapturingHandler();

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddVerificationServices(
                new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<String, String?>
                {
                    ["Email:Mode"] = "Resend",
                    ["Email:ResendApiKey"] = "re_test",
                    ["Email:From"] = "Acme <onboarding@resend.dev>"
                }).Build(),
                new FakeHostEnvironment { EnvironmentName = Environments.Development });
            services.AddSingleton<IHttpClientFactory>(new StubHttpClientFactory(handler));

            using var provider = services.BuildServiceProvider();
            var gateway = provider.GetRequiredService<IEmailGateway>();

            await gateway.SendAsync("user@example.com", "Subject", "Body", CancellationToken.None);

            Assert.Equal(HttpMethod.Post, handler.Method);
            Assert.Equal("https://api.resend.com/emails", handler.RequestUri?.ToString());
            Assert.Equal(new AuthenticationHeaderValue("Bearer", "re_test"), handler.Authorization);

            using var json = JsonDocument.Parse(handler.Body!);
            var root = json.RootElement;
            Assert.Equal("Acme <onboarding@resend.dev>", root.GetProperty("from").GetString());
            Assert.Equal("user@example.com", root.GetProperty("to")[0].GetString());
            Assert.Equal("Subject", root.GetProperty("subject").GetString());
            Assert.Equal("Body", root.GetProperty("text").GetString());
        }

        [Fact]
        public async Task NonSuccessStatus_IsReportedAsFailure()
        {
            var handler = new CapturingHandler(HttpStatusCode.Unauthorized);

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddVerificationServices(
                new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<String, String?>
                {
                    ["Email:Mode"] = "Resend",
                    ["Email:ResendApiKey"] = "re_test",
                    ["Email:From"] = "Acme <onboarding@resend.dev>"
                }).Build(),
                new FakeHostEnvironment { EnvironmentName = Environments.Development });
            services.AddSingleton<IHttpClientFactory>(new StubHttpClientFactory(handler));

            using var provider = services.BuildServiceProvider();
            var gateway = provider.GetRequiredService<IEmailGateway>();

            await Assert.ThrowsAsync<HttpRequestException>(
                () => gateway.SendAsync("user@example.com", "Subject", "Body", CancellationToken.None));
        }

        private sealed class StubHttpClientFactory(HttpMessageHandler handler) : IHttpClientFactory
        {
            public HttpClient CreateClient(String name) => new(handler, disposeHandler: false);
        }

        private sealed class CapturingHandler(HttpStatusCode statusCode = HttpStatusCode.OK) : HttpMessageHandler
        {
            public HttpMethod? Method { get; private set; }
            public Uri? RequestUri { get; private set; }
            public AuthenticationHeaderValue? Authorization { get; private set; }
            public String? Body { get; private set; }

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Method = request.Method;
                RequestUri = request.RequestUri;
                Authorization = request.Headers.Authorization;
                Body = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken);

                return new HttpResponseMessage(statusCode)
                {
                    Content = new StringContent("{\"id\":\"test\"}", Encoding.UTF8, "application/json")
                };
            }
        }
    }
}
