using AmazonIam.Models;

namespace AmazonIam.Requests.SigningCertificateApi;

/// <summary>
/// The inputs of the DeleteSigningCertificate operation.
/// </summary>
public sealed record DeleteSigningCertificateOperationRequest
{
    public required ActionDeleteSigningCertificateRequest Body { get; init; }
}
