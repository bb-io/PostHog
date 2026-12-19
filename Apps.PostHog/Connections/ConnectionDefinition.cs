using Apps.PostHog.Constants;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Connections;

namespace Apps.PostHog.Connections;

public class ConnectionDefinition : IConnectionDefinition
{
    public IEnumerable<ConnectionPropertyGroup> ConnectionPropertyGroups => new List<ConnectionPropertyGroup>
    {
        new()
        {
            Name = "Personal API key",
            AuthenticationType = ConnectionAuthenticationType.Undefined,
            ConnectionProperties =
            [
                new(CredsNames.Region)
                {
                    DisplayName = "Region",
                    Description = "Select the region where your PostHog Cloud project is hosted.",
                    DataItems =
                    [
                        new("eu", "Europe (EU)"),
                        new("us", "United States (US)")
                    ]
                },
                new(CredsNames.Project) { DisplayName = "Project ID" },
                new(CredsNames.Token) { DisplayName = "API key", Sensitive = true}
            ]
        }
    };

    public IEnumerable<AuthenticationCredentialsProvider> CreateAuthorizationCredentialsProviders(
        Dictionary<string, string> values)
    {
        return values
            .Select(x => new AuthenticationCredentialsProvider(x.Key, x.Value))
            .ToList();
    }
}
