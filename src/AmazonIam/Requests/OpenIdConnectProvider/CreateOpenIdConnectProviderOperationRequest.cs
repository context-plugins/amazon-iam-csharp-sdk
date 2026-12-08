using AmazonIam.Models;

namespace AmazonIam.Requests.OpenIdConnectProvider;

/// <summary>
/// The inputs of the CreateOpenIdConnectProvider operation.
/// </summary>
public sealed record CreateOpenIdConnectProviderOperationRequest
{
    public required ActionCreateOpenIdConnectProviderRequest Body { get; init; }
}
