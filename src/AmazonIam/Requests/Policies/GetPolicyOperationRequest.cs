using AmazonIam.Models;

namespace AmazonIam.Requests.Policies;

/// <summary>
/// The inputs of the GetPolicy operation.
/// </summary>
public sealed record GetPolicyOperationRequest
{
    public required ActionGetPolicyRequest Body { get; init; }
}
