using AmazonIam.Models;

namespace AmazonIam.Requests.GroupPolicy;

/// <summary>
/// The inputs of the PutGroupPolicy operation.
/// </summary>
public sealed record PutGroupPolicyOperationRequest
{
    public required ActionPutGroupPolicyRequest Body { get; init; }
}
