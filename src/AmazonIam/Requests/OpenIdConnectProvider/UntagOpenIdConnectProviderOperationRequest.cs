using AmazonIam.Models;

namespace AmazonIam.Requests.OpenIdConnectProvider;

/// <summary>
/// The inputs of the UntagOpenIdConnectProvider operation.
/// </summary>
public sealed record UntagOpenIdConnectProviderOperationRequest
{
    public required ActionUntagOpenIdConnectProviderRequest Body { get; init; }
}
