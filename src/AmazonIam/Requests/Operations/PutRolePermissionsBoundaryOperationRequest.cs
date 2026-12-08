using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the PutRolePermissionsBoundary operation.
/// </summary>
public sealed record PutRolePermissionsBoundaryOperationRequest
{
    public required ActionPutRolePermissionsBoundaryRequest Body { get; init; }
}
