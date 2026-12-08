using AmazonIam.Models;

namespace AmazonIam.Requests.Roles;

/// <summary>
/// The inputs of the CreateRole operation.
/// </summary>
public sealed record CreateRoleOperationRequest
{
    public required ActionCreateRoleRequest Body { get; init; }
}
