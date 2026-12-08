using AmazonIam.Models;

namespace AmazonIam.Requests.Roles;

/// <summary>
/// The inputs of the UpdateRole operation.
/// </summary>
public sealed record UpdateRoleOperationRequest
{
    public required ActionUpdateRoleRequest Body { get; init; }
}
