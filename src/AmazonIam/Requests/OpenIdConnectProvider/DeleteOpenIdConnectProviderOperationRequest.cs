using AmazonIam.Models;

namespace AmazonIam.Requests.OpenIdConnectProvider;

/// <summary>
/// The inputs of the DeleteOpenIdConnectProvider operation.
/// </summary>
public sealed record DeleteOpenIdConnectProviderOperationRequest
{
    public required ActionDeleteOpenIdConnectProviderRequest Body { get; init; }
}
