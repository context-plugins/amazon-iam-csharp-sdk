using AmazonIam.Models;

namespace AmazonIam.Requests.Groups;

/// <summary>
/// The inputs of the DeleteGroup operation.
/// </summary>
public sealed record DeleteGroupOperationRequest
{
    public required ActionDeleteGroupRequest Body { get; init; }
}
