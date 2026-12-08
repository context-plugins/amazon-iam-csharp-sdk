using AmazonIam.Models;

namespace AmazonIam.Requests.ServerCertificateApi;

/// <summary>
/// The inputs of the UpdateServerCertificate operation.
/// </summary>
public sealed record UpdateServerCertificateOperationRequest
{
    public required ActionUpdateServerCertificateRequest Body { get; init; }
}
