using AmazonIam.Models;

namespace AmazonIam.Requests.RolePolicy;

/// <summary>
/// The inputs of the PutRolePolicy operation.
/// </summary>
public sealed record PutRolePolicyOperationRequest
{
    public required ActionPutRolePolicyRequest Body { get; init; }
}
