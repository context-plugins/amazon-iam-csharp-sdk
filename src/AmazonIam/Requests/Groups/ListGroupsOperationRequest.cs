using AmazonIam.Models;

namespace AmazonIam.Requests.Groups;

/// <summary>
/// The inputs of the ListGroups operation.
/// </summary>
public sealed record ListGroupsOperationRequest
{
    public required ActionListGroupsRequest Body { get; init; }
}
