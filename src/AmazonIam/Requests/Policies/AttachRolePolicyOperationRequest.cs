using AmazonIam.Models;

namespace AmazonIam.Requests.Policies;

/// <summary>
/// The inputs of the AttachRolePolicy operation.
/// </summary>
public sealed record AttachRolePolicyOperationRequest
{
    public required ActionAttachRolePolicyRequest Body { get; init; }
}
