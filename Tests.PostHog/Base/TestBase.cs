using System.Text.Json;
using Apps.PostHog.Connections;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Tests.PostHog.Base;

public abstract class TestBase
{
    private InvocationContext? context;
    protected InvocationContext Context => context ??= CreateContext();

    protected static InvocationContext CreateContext()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path))
            Assert.Inconclusive("Copy appsettings.json.example to appsettings.json and configure the live PostHog connection.");

        using var settings = JsonDocument.Parse(File.ReadAllText(path));
        var values = settings.RootElement.GetProperty("ConnectionDefinition").Deserialize<Dictionary<string, string>>();
        if (values == null || string.IsNullOrWhiteSpace(values.GetValueOrDefault("token")))
            Assert.Inconclusive("Enter the read-only PostHog API key in appsettings.json.");

        return new InvocationContext
        {
            AuthenticationCredentialsProviders = new ConnectionDefinition().CreateAuthorizationCredentialsProviders(values).ToArray()
        };
    }
}
