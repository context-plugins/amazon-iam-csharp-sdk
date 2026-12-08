using AmazonIam.Models;

namespace AmazonIam.Requests.Groups;

/// <summary>
/// The inputs of the CreateGroup operation.
/// </summary>
public sealed record CreateGroupOperationRequest
{
    public required ActionCreateGroupRequest Body { get; init; }
}
