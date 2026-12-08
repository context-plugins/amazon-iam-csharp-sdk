using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ImportCrl2 operation.
/// </summary>
public sealed record ImportCrl2Request
{
    public CrlsRequest? Body { get; init; }
}
