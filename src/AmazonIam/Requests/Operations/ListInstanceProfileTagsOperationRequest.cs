using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ListInstanceProfileTags operation.
/// </summary>
public sealed record ListInstanceProfileTagsOperationRequest
{
    public required ActionListInstanceProfileTagsRequest Body { get; init; }
}
