using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the EnableOutboundWebIdentityFederation operation.
/// </summary>
public sealed record EnableOutboundWebIdentityFederationRequest
{
    public required ActionEnableOutboundWebIdentityFederationRequest Body { get; init; }
}
