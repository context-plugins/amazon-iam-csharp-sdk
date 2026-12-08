using AmazonIam.Models;

namespace AmazonIam.Requests.UserPolicy;

/// <summary>
/// The inputs of the AttachUserPolicy2 operation.
/// </summary>
public sealed record AttachUserPolicy2Request
{
    public required ActionAttachUserPolicyRequest Body { get; init; }
}
