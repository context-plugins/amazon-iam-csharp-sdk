namespace AmazonIam.Requests.Trustanchor;

/// <summary>
/// The inputs of the GetTrustAnchor operation.
/// </summary>
public sealed record GetTrustAnchorRequest
{
    /// <summary>
    /// The unique identifier of the trust anchor.
    /// </summary>
    public required string TrustAnchorId { get; init; }
}
