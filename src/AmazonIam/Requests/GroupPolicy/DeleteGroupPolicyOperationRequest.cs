using AmazonIam.Models;

namespace AmazonIam.Requests.GroupPolicy;

/// <summary>
/// The inputs of the DeleteGroupPolicy operation.
/// </summary>
public sealed record DeleteGroupPolicyOperationRequest
{
    public required ActionDeleteGroupPolicyRequest Body { get; init; }
}
