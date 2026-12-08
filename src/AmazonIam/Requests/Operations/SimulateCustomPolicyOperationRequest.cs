using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the SimulateCustomPolicy operation.
/// </summary>
public sealed record SimulateCustomPolicyOperationRequest
{
    public required ActionSimulateCustomPolicyRequest Body { get; init; }
}
