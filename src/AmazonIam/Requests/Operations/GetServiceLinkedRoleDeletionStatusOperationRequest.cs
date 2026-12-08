using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetServiceLinkedRoleDeletionStatus operation.
/// </summary>
public sealed record GetServiceLinkedRoleDeletionStatusOperationRequest
{
    public required ActionGetServiceLinkedRoleDeletionStatusRequest Body { get; init; }
}
