using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ListEntitiesForPolicy operation.
/// </summary>
public sealed record ListEntitiesForPolicyOperationRequest
{
    public required ActionListEntitiesForPolicyRequest Body { get; init; }
}
