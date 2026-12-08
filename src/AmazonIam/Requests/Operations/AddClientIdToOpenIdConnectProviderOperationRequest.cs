using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the AddClientIdToOpenIdConnectProvider operation.
/// </summary>
public sealed record AddClientIdToOpenIdConnectProviderOperationRequest
{
    public required ActionAddClientIdToOpenIdConnectProviderRequest Body { get; init; }
}
