using AmazonIam.Models;

namespace AmazonIam.Requests.GroupPolicy;

/// <summary>
/// The inputs of the ListGroupPolicies operation.
/// </summary>
public sealed record ListGroupPoliciesOperationRequest
{
    public required ActionListGroupPoliciesRequest Body { get; init; }
}
