using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the PutUserPermissionsBoundary operation.
/// </summary>
public sealed record PutUserPermissionsBoundaryOperationRequest
{
    public required ActionPutUserPermissionsBoundaryRequest Body { get; init; }
}
