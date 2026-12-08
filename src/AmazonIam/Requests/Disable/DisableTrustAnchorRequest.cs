namespace AmazonIam.Requests.Disable;

/// <summary>
/// The inputs of the DisableTrustAnchor operation.
/// </summary>
public sealed record DisableTrustAnchorRequest
{
    /// <summary>
    /// The unique identifier of the trust anchor.
    /// </summary>
    public required string TrustAnchorId { get; init; }
}
