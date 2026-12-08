using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the DeleteUserPermissionsBoundary operation.
/// </summary>
public sealed record DeleteUserPermissionsBoundaryOperationRequest
{
    public required ActionDeleteUserPermissionsBoundaryRequest Body { get; init; }
}
