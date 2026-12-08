using AmazonIam.Models;

namespace AmazonIam.Requests.Groups;

/// <summary>
/// The inputs of the RemoveUserFromGroup operation.
/// </summary>
public sealed record RemoveUserFromGroupOperationRequest
{
    public required ActionRemoveUserFromGroupRequest Body { get; init; }
}
