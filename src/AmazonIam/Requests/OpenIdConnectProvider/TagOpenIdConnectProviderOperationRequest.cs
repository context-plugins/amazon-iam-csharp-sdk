using AmazonIam.Models;

namespace AmazonIam.Requests.OpenIdConnectProvider;

/// <summary>
/// The inputs of the TagOpenIdConnectProvider operation.
/// </summary>
public sealed record TagOpenIdConnectProviderOperationRequest
{
    public required ActionTagOpenIdConnectProviderRequest Body { get; init; }
}
