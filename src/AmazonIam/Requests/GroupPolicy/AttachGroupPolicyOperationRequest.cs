using AmazonIam.Models;

namespace AmazonIam.Requests.GroupPolicy;

/// <summary>
/// The inputs of the AttachGroupPolicy operation.
/// </summary>
public sealed record AttachGroupPolicyOperationRequest
{
    public required ActionAttachGroupPolicyRequest Body { get; init; }
}
