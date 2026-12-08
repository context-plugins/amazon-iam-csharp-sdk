namespace AmazonIam.Requests.Crl;

/// <summary>
/// The inputs of the GetCrl operation.
/// </summary>
public sealed record GetCrlRequest
{
    /// <summary>
    /// The unique identifier of the certificate revocation list (CRL).
    /// </summary>
    public required string CrlId { get; init; }
}
