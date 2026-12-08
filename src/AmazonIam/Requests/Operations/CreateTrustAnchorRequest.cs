using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the CreateTrustAnchor operation.
/// </summary>
public sealed record CreateTrustAnchorRequest
{
    public TrustanchorsRequest? Body { get; init; }
}
