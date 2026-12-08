using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the UploadServerCertificate operation.
/// </summary>
public sealed record UploadServerCertificateOperationRequest
{
    public required ActionUploadServerCertificateRequest Body { get; init; }
}
