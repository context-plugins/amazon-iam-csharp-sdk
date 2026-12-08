using AmazonIam.Models;

namespace AmazonIam.Requests.Groups;

/// <summary>
/// The inputs of the AddUserToGroup operation.
/// </summary>
public sealed record AddUserToGroupOperationRequest
{
    public required ActionAddUserToGroupRequest Body { get; init; }
}
