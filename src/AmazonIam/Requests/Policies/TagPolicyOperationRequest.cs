using AmazonIam.Models;

namespace AmazonIam.Requests.Policies;

/// <summary>
/// The inputs of the TagPolicy operation.
/// </summary>
public sealed record TagPolicyOperationRequest
{
    public required ActionTagPolicyRequest Body { get; init; }
}
