using AmazonIam.Models;

namespace AmazonIam.Requests.Roles;

/// <summary>
/// The inputs of the DeleteRole operation.
/// </summary>
public sealed record DeleteRoleOperationRequest
{
    public required ActionDeleteRoleRequest Body { get; init; }
}
