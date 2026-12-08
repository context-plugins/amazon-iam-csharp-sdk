using AmazonIam.Models;

namespace AmazonIam.Requests.Roles;

/// <summary>
/// The inputs of the AddRoleToInstanceProfile operation.
/// </summary>
public sealed record AddRoleToInstanceProfileOperationRequest
{
    public required ActionAddRoleToInstanceProfileRequest Body { get; init; }
}
