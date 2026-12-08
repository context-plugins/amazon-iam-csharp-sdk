using AmazonIam.Models;

namespace AmazonIam.Requests.Policies;

/// <summary>
/// The inputs of the DetachRolePolicy operation.
/// </summary>
public sealed record DetachRolePolicyOperationRequest
{
    public required ActionDetachRolePolicyRequest Body { get; init; }
}
