using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the DeleteServiceLinkedRole operation.
/// </summary>
public sealed record DeleteServiceLinkedRoleOperationRequest
{
    public required ActionDeleteServiceLinkedRoleRequest Body { get; init; }
}
