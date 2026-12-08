using AmazonIam.Models;

namespace AmazonIam.Requests.Users;

/// <summary>
/// The inputs of the ListUsers operation.
/// </summary>
public sealed record ListUsersOperationRequest
{
    public required ActionListUsersRequest Body { get; init; }
}
