using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the UpdateOpenIdConnectProviderThumbprint operation.
/// </summary>
public sealed record UpdateOpenIdConnectProviderThumbprintOperationRequest
{
    public required ActionUpdateOpenIdConnectProviderThumbprintRequest Body { get; init; }
}
