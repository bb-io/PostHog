using Apps.PostHog.Api;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Connections;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Apps.PostHog.Connections;

public class ConnectionValidator : IConnectionValidator
{
    public async ValueTask<ConnectionValidationResponse> ValidateConnection(
        IEnumerable<AuthenticationCredentialsProvider> credentials, CancellationToken cancellationToken)
    {
        try
        {
            var client = new Client(credentials);
            await client.Execute(new { query = new { kind = "HogQLQuery", query = "SELECT 1" } }, cancellationToken);
            return new() { IsValid = true, Message = "Success" };
        }
        catch (PluginMisconfigurationException ex)
        {
            return new() { IsValid = false, Message = ex.Message };
        }
    }
}
