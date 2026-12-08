using AmazonIam.Models;

namespace AmazonIam.Requests.SigningCertificateApi;

/// <summary>
/// The inputs of the UpdateSigningCertificate operation.
/// </summary>
public sealed record UpdateSigningCertificateOperationRequest
{
    public required ActionUpdateSigningCertificateRequest Body { get; init; }
}
