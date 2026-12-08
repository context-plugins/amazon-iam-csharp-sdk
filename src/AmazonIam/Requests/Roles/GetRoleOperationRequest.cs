using AmazonIam.Models;

namespace AmazonIam.Requests.Roles;

/// <summary>
/// The inputs of the GetRole operation.
/// </summary>
public sealed record GetRoleOperationRequest
{
    public required ActionGetRoleRequest Body { get; init; }
}
