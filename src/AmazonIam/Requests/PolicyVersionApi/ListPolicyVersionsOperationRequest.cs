using AmazonIam.Models;

namespace AmazonIam.Requests.PolicyVersionApi;

/// <summary>
/// The inputs of the ListPolicyVersions operation.
/// </summary>
public sealed record ListPolicyVersionsOperationRequest
{
    public required ActionListPolicyVersionsRequest Body { get; init; }
}
