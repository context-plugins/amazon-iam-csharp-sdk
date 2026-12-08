using AmazonIam.Models;

namespace AmazonIam.Requests.Crl;

/// <summary>
/// The inputs of the ImportCrl operation.
/// </summary>
public sealed record ImportCrlRequest
{
    public CrlsRequest? Body { get; init; }
}
