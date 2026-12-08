using AmazonIam.Models;

namespace AmazonIam.Requests.AccessKeys;

/// <summary>
/// The inputs of the CreateAccessKey operation.
/// </summary>
public sealed record CreateAccessKeyOperationRequest
{
    public required ActionCreateAccessKeyRequest Body { get; init; }
}
