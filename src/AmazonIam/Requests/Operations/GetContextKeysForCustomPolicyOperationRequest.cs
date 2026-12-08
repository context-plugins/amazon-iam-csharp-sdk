using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetContextKeysForCustomPolicy operation.
/// </summary>
public sealed record GetContextKeysForCustomPolicyOperationRequest
{
    public required ActionGetContextKeysForCustomPolicyRequest Body { get; init; }
}
