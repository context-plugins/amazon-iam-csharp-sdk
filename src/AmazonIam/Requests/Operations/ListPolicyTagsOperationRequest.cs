using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ListPolicyTags operation.
/// </summary>
public sealed record ListPolicyTagsOperationRequest
{
    public required ActionListPolicyTagsRequest Body { get; init; }
}
