using AmazonIam.Models;

namespace AmazonIam.Requests.Policies;

/// <summary>
/// The inputs of the DeletePolicy operation.
/// </summary>
public sealed record DeletePolicyOperationRequest
{
    public required ActionDeletePolicyRequest Body { get; init; }
}
