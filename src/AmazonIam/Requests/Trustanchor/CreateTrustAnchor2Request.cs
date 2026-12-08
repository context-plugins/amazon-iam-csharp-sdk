using AmazonIam.Models;

namespace AmazonIam.Requests.Trustanchor;

/// <summary>
/// The inputs of the CreateTrustAnchor2 operation.
/// </summary>
public sealed record CreateTrustAnchor2Request
{
    public TrustanchorsRequest? Body { get; init; }
}
