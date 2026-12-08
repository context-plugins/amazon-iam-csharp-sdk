using AmazonIam.Models;

namespace AmazonIam.Requests.Roles;

/// <summary>
/// The inputs of the UntagRole operation.
/// </summary>
public sealed record UntagRoleOperationRequest
{
    public required ActionUntagRoleRequest Body { get; init; }
}
