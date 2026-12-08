using AmazonIam.Models;

namespace AmazonIam.Requests.SigningCertificateApi;

/// <summary>
/// The inputs of the ListSigningCertificates operation.
/// </summary>
public sealed record ListSigningCertificatesOperationRequest
{
    public required ActionListSigningCertificatesRequest Body { get; init; }
}
