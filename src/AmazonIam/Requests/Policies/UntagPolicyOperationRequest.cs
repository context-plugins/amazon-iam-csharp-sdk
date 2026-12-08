using AmazonIam.Models;

namespace AmazonIam.Requests.Policies;

/// <summary>
/// The inputs of the UntagPolicy operation.
/// </summary>
public sealed record UntagPolicyOperationRequest
{
    public required ActionUntagPolicyRequest Body { get; init; }
}
