namespace AmazonIam.Requests.Disable;

/// <summary>
/// The inputs of the DisableCrl operation.
/// </summary>
public sealed record DisableCrlRequest
{
    /// <summary>
    /// The unique identifier of the certificate revocation list (CRL).
    /// </summary>
    public required string CrlId { get; init; }
}
