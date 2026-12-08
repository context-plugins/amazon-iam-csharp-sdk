using AmazonIam.Models;

namespace AmazonIam.Requests.Groups;

/// <summary>
/// The inputs of the UpdateGroup operation.
/// </summary>
public sealed record UpdateGroupOperationRequest
{
    public required ActionUpdateGroupRequest Body { get; init; }
}
