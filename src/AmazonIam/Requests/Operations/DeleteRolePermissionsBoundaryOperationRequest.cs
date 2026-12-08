using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the DeleteRolePermissionsBoundary operation.
/// </summary>
public sealed record DeleteRolePermissionsBoundaryOperationRequest
{
    public required ActionDeleteRolePermissionsBoundaryRequest Body { get; init; }
}
