using AmazonIam.Models;

namespace AmazonIam.Requests.Trustanchor;

/// <summary>
/// The inputs of the UpdateTrustAnchor operation.
/// </summary>
public sealed record UpdateTrustAnchorRequest
{
    /// <summary>
    /// The unique identifier of the trust anchor.
    /// </summary>
    public required string TrustAnchorId { get; init; }

    public TrustanchorRequest? Body { get; init; }
}
