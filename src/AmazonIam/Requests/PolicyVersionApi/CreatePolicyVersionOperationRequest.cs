using AmazonIam.Models;

namespace AmazonIam.Requests.PolicyVersionApi;

/// <summary>
/// The inputs of the CreatePolicyVersion operation.
/// </summary>
public sealed record CreatePolicyVersionOperationRequest
{
    public required ActionCreatePolicyVersionRequest Body { get; init; }
}
