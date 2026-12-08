using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetContextKeysForPrincipalPolicy operation.
/// </summary>
public sealed record GetContextKeysForPrincipalPolicyOperationRequest
{
    public required ActionGetContextKeysForPrincipalPolicyRequest Body { get; init; }
}
