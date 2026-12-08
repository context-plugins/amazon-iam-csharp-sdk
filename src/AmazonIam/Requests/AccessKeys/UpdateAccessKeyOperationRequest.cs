using AmazonIam.Models;

namespace AmazonIam.Requests.AccessKeys;

/// <summary>
/// The inputs of the UpdateAccessKey operation.
/// </summary>
public sealed record UpdateAccessKeyOperationRequest
{
    public required ActionUpdateAccessKeyRequest Body { get; init; }
}
