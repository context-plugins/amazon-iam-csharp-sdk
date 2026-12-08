using AmazonIam.Models;

namespace AmazonIam.Requests.Users;

/// <summary>
/// The inputs of the RemoveUserFromGroup2 operation.
/// </summary>
public sealed record RemoveUserFromGroup2Request
{
    public required ActionRemoveUserFromGroupRequest Body { get; init; }
}
