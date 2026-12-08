using AmazonIam.Models;

namespace AmazonIam.Requests.UserPolicy;

/// <summary>
/// The inputs of the ListUserPolicies operation.
/// </summary>
public sealed record ListUserPoliciesOperationRequest
{
    public required ActionListUserPoliciesRequest Body { get; init; }
}
