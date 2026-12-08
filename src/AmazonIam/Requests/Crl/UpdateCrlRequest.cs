using AmazonIam.Models;

namespace AmazonIam.Requests.Crl;

/// <summary>
/// The inputs of the UpdateCrl operation.
/// </summary>
public sealed record UpdateCrlRequest
{
    /// <summary>
    /// The unique identifier of the certificate revocation list (CRL).
    /// </summary>
    public required string CrlId { get; init; }

    public CrlRequest? Body { get; init; }
}
