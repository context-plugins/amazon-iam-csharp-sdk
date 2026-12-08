using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ListRoleTags operation.
/// </summary>
public sealed record ListRoleTagsOperationRequest
{
    public required ActionListRoleTagsRequest Body { get; init; }
}
