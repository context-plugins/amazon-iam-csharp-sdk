using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the DisableOutboundWebIdentityFederation operation.
/// </summary>
public sealed record DisableOutboundWebIdentityFederationRequest
{
    public required ActionDisableOutboundWebIdentityFederationRequest Body { get; init; }
}
