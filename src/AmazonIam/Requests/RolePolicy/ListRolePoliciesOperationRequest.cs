using AmazonIam.Models;

namespace AmazonIam.Requests.RolePolicy;

/// <summary>
/// The inputs of the ListRolePolicies operation.
/// </summary>
public sealed record ListRolePoliciesOperationRequest
{
    public required ActionListRolePoliciesRequest Body { get; init; }
}
