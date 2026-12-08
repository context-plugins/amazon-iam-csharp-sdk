using AmazonIam.Models;

namespace AmazonIam.Requests.UserPolicy;

/// <summary>
/// The inputs of the PutUserPolicy operation.
/// </summary>
public sealed record PutUserPolicyOperationRequest
{
    public required ActionPutUserPolicyRequest Body { get; init; }
}
