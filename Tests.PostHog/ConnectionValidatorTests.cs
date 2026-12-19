using Apps.PostHog.Connections;
using Apps.PostHog.Constants;
using Blackbird.Applications.Sdk.Common.Authentication;
using Tests.PostHog.Base;

namespace Tests.PostHog;

[TestClass]
public class ConnectionValidatorTests(TestContext testContext) : TestBase
{
    [TestMethod]
    public async Task Connection_ReadOnlyKey_Validates()
    {
        // Arrange
        var validator = new ConnectionValidator();
        var credentials = Context.AuthenticationCredentialsProviders;

        // Act
        var result = await validator.ValidateConnection(credentials, testContext.CancellationToken);

        // Assert
        Assert.IsTrue(result.IsValid);
    }

    [TestMethod]
    public async Task Connection_InvalidApiKey_FailsValidation()
    {
        // Arrange
        var validator = new ConnectionValidator();
        var credentials = Context.AuthenticationCredentialsProviders
            .Select(credential => credential.KeyName == CredsNames.Token
                ? new AuthenticationCredentialsProvider(CredsNames.Token, "phx_invalid_test_key")
                : credential)
            .ToArray();

        // Act
        var result = await validator.ValidateConnection(credentials, testContext.CancellationToken);

        // Assert
        Assert.IsFalse(result.IsValid);
    }
}

