using AmazonIam.Models;

namespace AmazonIam.Requests.ServerCertificateApi;

/// <summary>
/// The inputs of the DeleteServerCertificate operation.
/// </summary>
public sealed record DeleteServerCertificateOperationRequest
{
    public required ActionDeleteServerCertificateRequest Body { get; init; }
}
