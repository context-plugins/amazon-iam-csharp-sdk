using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ListAttachedGroupPolicies operation.
/// </summary>
public sealed record ListAttachedGroupPoliciesOperationRequest
{
    public required ActionListAttachedGroupPoliciesRequest Body { get; init; }
}
