using AmazonIam.Models;

namespace AmazonIam.Requests.Policies;

/// <summary>
/// The inputs of the ListPolicies operation.
/// </summary>
public sealed record ListPoliciesOperationRequest
{
    public required ActionListPoliciesRequest Body { get; init; }
}
