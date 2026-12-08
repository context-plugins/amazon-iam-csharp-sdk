using AmazonIam.Models;

namespace AmazonIam.Requests.ServerCertificateApi;

/// <summary>
/// The inputs of the GetServerCertificate operation.
/// </summary>
public sealed record GetServerCertificateOperationRequest
{
    public required ActionGetServerCertificateRequest Body { get; init; }
}
