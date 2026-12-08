using AmazonIam.Models;

namespace AmazonIam.Requests.RolePolicy;

/// <summary>
/// The inputs of the DetachRolePolicy2 operation.
/// </summary>
public sealed record DetachRolePolicy2Request
{
    public required ActionDetachRolePolicyRequest Body { get; init; }
}
