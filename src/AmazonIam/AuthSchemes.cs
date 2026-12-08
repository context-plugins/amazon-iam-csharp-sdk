using AmazonIam.Core;
using AmazonIam.Core.Authentication;
using AmazonIam.Core.Authentication.ApiKey;

namespace AmazonIam;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonIamClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_IAM_SIGV4"));
    }
}
