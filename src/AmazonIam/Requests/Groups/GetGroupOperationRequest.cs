using AmazonIam.Models;

namespace AmazonIam.Requests.Groups;

/// <summary>
/// The inputs of the GetGroup operation.
/// </summary>
public sealed record GetGroupOperationRequest
{
    public required ActionGetGroupRequest Body { get; init; }
}
