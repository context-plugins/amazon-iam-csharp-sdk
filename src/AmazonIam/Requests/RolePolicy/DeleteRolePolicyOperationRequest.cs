using AmazonIam.Models;

namespace AmazonIam.Requests.RolePolicy;

/// <summary>
/// The inputs of the DeleteRolePolicy operation.
/// </summary>
public sealed record DeleteRolePolicyOperationRequest
{
    public required ActionDeleteRolePolicyRequest Body { get; init; }
}
