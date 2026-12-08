using AmazonIam.Models;

namespace AmazonIam.Requests.Policies;

/// <summary>
/// The inputs of the CreatePolicy operation.
/// </summary>
public sealed record CreatePolicyOperationRequest
{
    public required ActionCreatePolicyRequest Body { get; init; }
}
