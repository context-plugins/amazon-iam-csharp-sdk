using AmazonIam.Models;

namespace AmazonIam.Requests.PolicyVersionApi;

/// <summary>
/// The inputs of the GetPolicyVersion operation.
/// </summary>
public sealed record GetPolicyVersionOperationRequest
{
    public required ActionGetPolicyVersionRequest Body { get; init; }
}
