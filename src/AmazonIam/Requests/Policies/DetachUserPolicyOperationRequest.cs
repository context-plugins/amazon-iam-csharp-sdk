using AmazonIam.Models;

namespace AmazonIam.Requests.Policies;

/// <summary>
/// The inputs of the DetachUserPolicy operation.
/// </summary>
public sealed record DetachUserPolicyOperationRequest
{
    public required ActionDetachUserPolicyRequest Body { get; init; }
}
