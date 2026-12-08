using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ListAttachedUserPolicies operation.
/// </summary>
public sealed record ListAttachedUserPoliciesOperationRequest
{
    public required ActionListAttachedUserPoliciesRequest Body { get; init; }
}
