using AmazonIam.Models;

namespace AmazonIam.Requests.GroupPolicy;

/// <summary>
/// The inputs of the GetGroupPolicy operation.
/// </summary>
public sealed record GetGroupPolicyOperationRequest
{
    public required ActionGetGroupPolicyRequest Body { get; init; }
}
