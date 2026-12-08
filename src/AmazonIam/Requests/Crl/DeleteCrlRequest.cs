namespace AmazonIam.Requests.Crl;

/// <summary>
/// The inputs of the DeleteCrl operation.
/// </summary>
public sealed record DeleteCrlRequest
{
    /// <summary>
    /// The unique identifier of the certificate revocation list (CRL).
    /// </summary>
    public required string CrlId { get; init; }
}
