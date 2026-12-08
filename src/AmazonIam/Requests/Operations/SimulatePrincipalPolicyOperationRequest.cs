using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the SimulatePrincipalPolicy operation.
/// </summary>
public sealed record SimulatePrincipalPolicyOperationRequest
{
    public required ActionSimulatePrincipalPolicyRequest Body { get; init; }
}
