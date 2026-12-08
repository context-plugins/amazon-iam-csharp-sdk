using AmazonIam.Models;

namespace AmazonIam.Requests.ServerCertificateApi;

/// <summary>
/// The inputs of the ListServerCertificates operation.
/// </summary>
public sealed record ListServerCertificatesOperationRequest
{
    public required ActionListServerCertificatesRequest Body { get; init; }
}
