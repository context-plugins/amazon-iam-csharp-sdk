using AmazonIam.Models;

namespace AmazonIam.Requests.RolePolicy;

/// <summary>
/// The inputs of the AttachRolePolicy2 operation.
/// </summary>
public sealed record AttachRolePolicy2Request
{
    public required ActionAttachRolePolicyRequest Body { get; init; }
}
