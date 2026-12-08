using AmazonIam.Models;

namespace AmazonIam.Requests.RolePolicy;

/// <summary>
/// The inputs of the GetRolePolicy operation.
/// </summary>
public sealed record GetRolePolicyOperationRequest
{
    public required ActionGetRolePolicyRequest Body { get; init; }
}
