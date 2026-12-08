using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetOutboundWebIdentityFederationInfo operation.
/// </summary>
public sealed record GetOutboundWebIdentityFederationInfoRequest
{
    public required ActionGetOutboundWebIdentityFederationInfoRequest Body { get; init; }
}
