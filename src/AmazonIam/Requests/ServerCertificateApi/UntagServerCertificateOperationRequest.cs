using AmazonIam.Models;

namespace AmazonIam.Requests.ServerCertificateApi;

/// <summary>
/// The inputs of the UntagServerCertificate operation.
/// </summary>
public sealed record UntagServerCertificateOperationRequest
{
    public required ActionUntagServerCertificateRequest Body { get; init; }
}
