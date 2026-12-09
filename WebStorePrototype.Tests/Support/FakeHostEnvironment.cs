using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace WebStorePrototype.Tests.Support
{
    internal sealed class FakeHostEnvironment : IHostEnvironment
    {
        public String EnvironmentName { get; set; } = Environments.Development;
        public String ApplicationName { get; set; } = "WebStorePrototype.Tests";
        public String ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
