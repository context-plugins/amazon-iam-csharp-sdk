using AmazonIam.Models;

namespace AmazonIam.Requests.Roles;

/// <summary>
/// The inputs of the ListRoles operation.
/// </summary>
public sealed record ListRolesOperationRequest
{
    public required ActionListRolesRequest Body { get; init; }
}
