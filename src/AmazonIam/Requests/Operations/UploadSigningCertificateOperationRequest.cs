using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the UploadSigningCertificate operation.
/// </summary>
public sealed record UploadSigningCertificateOperationRequest
{
    public required ActionUploadSigningCertificateRequest Body { get; init; }
}
