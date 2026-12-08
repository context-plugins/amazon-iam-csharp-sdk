using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the RemoveClientIdFromOpenIdConnectProvider operation.
/// </summary>
public sealed record RemoveClientIdFromOpenIdConnectProviderOperationRequest
{
    public required ActionRemoveClientIdFromOpenIdConnectProviderRequest Body { get; init; }
}
