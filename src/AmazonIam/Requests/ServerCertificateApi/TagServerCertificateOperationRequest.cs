using AmazonIam.Models;

namespace AmazonIam.Requests.ServerCertificateApi;

/// <summary>
/// The inputs of the TagServerCertificate operation.
/// </summary>
public sealed record TagServerCertificateOperationRequest
{
    public required ActionTagServerCertificateRequest Body { get; init; }
}
