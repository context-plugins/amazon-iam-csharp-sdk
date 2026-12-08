using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the CreateServiceLinkedRole operation.
/// </summary>
public sealed record CreateServiceLinkedRoleOperationRequest
{
    public required ActionCreateServiceLinkedRoleRequest Body { get; init; }
}
