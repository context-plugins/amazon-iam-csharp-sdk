using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ListAttachedRolePolicies operation.
/// </summary>
public sealed record ListAttachedRolePoliciesOperationRequest
{
    public required ActionListAttachedRolePoliciesRequest Body { get; init; }
}
