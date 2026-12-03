using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace AgroTrace.Tests.Support;

/// <summary>
/// Levanta la API con el entorno "Test" (appsettings.Test.json) y una base InMemory aislada por fábrica.
/// </summary>
public sealed class ApiTestFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["PersistenceOptions:DatabaseMemoryName"] = $"AgroTraceTests-{Guid.NewGuid():N}"
            });
        });
    }
}
