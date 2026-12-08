using AmazonIam.Models;

namespace AmazonIam.Requests.Groups;

/// <summary>
/// The inputs of the ListGroupsForUser operation.
/// </summary>
public sealed record ListGroupsForUserOperationRequest
{
    public required ActionListGroupsForUserRequest Body { get; init; }
}
