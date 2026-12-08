namespace AmazonIam.Requests.Enable;

/// <summary>
/// The inputs of the EnableCrl operation.
/// </summary>
public sealed record EnableCrlRequest
{
    /// <summary>
    /// The unique identifier of the certificate revocation list (CRL).
    /// </summary>
    public required string CrlId { get; init; }
}
