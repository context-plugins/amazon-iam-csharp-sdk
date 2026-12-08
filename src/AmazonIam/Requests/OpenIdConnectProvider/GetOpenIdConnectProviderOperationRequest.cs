using AmazonIam.Models;

namespace AmazonIam.Requests.OpenIdConnectProvider;

/// <summary>
/// The inputs of the GetOpenIdConnectProvider operation.
/// </summary>
public sealed record GetOpenIdConnectProviderOperationRequest
{
    public required ActionGetOpenIdConnectProviderRequest Body { get; init; }
}
