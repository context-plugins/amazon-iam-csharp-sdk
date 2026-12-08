using AmazonIam.Models;

namespace AmazonIam.Requests.AccessKeys;

/// <summary>
/// The inputs of the DeleteAccessKey operation.
/// </summary>
public sealed record DeleteAccessKeyOperationRequest
{
    public required ActionDeleteAccessKeyRequest Body { get; init; }
}
