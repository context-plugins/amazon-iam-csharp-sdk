using AmazonIam.Models;

namespace AmazonIam.Requests.UserPolicy;

/// <summary>
/// The inputs of the DetachUserPolicy2 operation.
/// </summary>
public sealed record DetachUserPolicy2Request
{
    public required ActionDetachUserPolicyRequest Body { get; init; }
}
