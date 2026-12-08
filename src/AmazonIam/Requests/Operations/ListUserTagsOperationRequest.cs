using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ListUserTags operation.
/// </summary>
public sealed record ListUserTagsOperationRequest
{
    public required ActionListUserTagsRequest Body { get; init; }
}
