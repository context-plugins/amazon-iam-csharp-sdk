using AmazonIam.Models;

namespace AmazonIam.Requests.PolicyVersionApi;

/// <summary>
/// The inputs of the DeletePolicyVersion operation.
/// </summary>
public sealed record DeletePolicyVersionOperationRequest
{
    public required ActionDeletePolicyVersionRequest Body { get; init; }
}
