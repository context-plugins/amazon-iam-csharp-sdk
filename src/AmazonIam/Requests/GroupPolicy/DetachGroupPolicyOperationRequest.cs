using AmazonIam.Models;

namespace AmazonIam.Requests.GroupPolicy;

/// <summary>
/// The inputs of the DetachGroupPolicy operation.
/// </summary>
public sealed record DetachGroupPolicyOperationRequest
{
    public required ActionDetachGroupPolicyRequest Body { get; init; }
}
