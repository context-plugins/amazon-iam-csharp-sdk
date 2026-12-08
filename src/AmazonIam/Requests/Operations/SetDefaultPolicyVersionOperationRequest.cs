using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the SetDefaultPolicyVersion operation.
/// </summary>
public sealed record SetDefaultPolicyVersionOperationRequest
{
    public required ActionSetDefaultPolicyVersionRequest Body { get; init; }
}
