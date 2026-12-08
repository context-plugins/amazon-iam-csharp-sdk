namespace AmazonIam.Requests.Enable;

/// <summary>
/// The inputs of the EnableTrustAnchor operation.
/// </summary>
public sealed record EnableTrustAnchorRequest
{
    /// <summary>
    /// The unique identifier of the trust anchor.
    /// </summary>
    public required string TrustAnchorId { get; init; }
}
