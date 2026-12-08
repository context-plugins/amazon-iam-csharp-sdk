namespace AmazonIam.Requests.Trustanchor;

/// <summary>
/// The inputs of the DeleteTrustAnchor operation.
/// </summary>
public sealed record DeleteTrustAnchorRequest
{
    /// <summary>
    /// The unique identifier of the trust anchor.
    /// </summary>
    public required string TrustAnchorId { get; init; }
}
