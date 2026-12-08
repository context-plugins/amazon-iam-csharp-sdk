using AmazonIam.Models;

namespace AmazonIam.Requests.Policies;

/// <summary>
/// The inputs of the AttachUserPolicy operation.
/// </summary>
public sealed record AttachUserPolicyOperationRequest
{
    public required ActionAttachUserPolicyRequest Body { get; init; }
}
