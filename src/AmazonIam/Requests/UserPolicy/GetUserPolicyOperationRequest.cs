using AmazonIam.Models;

namespace AmazonIam.Requests.UserPolicy;

/// <summary>
/// The inputs of the GetUserPolicy operation.
/// </summary>
public sealed record GetUserPolicyOperationRequest
{
    public required ActionGetUserPolicyRequest Body { get; init; }
}
