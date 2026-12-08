using AmazonIam.Models;

namespace AmazonIam.Requests.Users;

/// <summary>
/// The inputs of the AddUserToGroup2 operation.
/// </summary>
public sealed record AddUserToGroup2Request
{
    public required ActionAddUserToGroupRequest Body { get; init; }
}
