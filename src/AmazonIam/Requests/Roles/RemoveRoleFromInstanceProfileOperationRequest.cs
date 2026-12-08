using AmazonIam.Models;

namespace AmazonIam.Requests.Roles;

/// <summary>
/// The inputs of the RemoveRoleFromInstanceProfile operation.
/// </summary>
public sealed record RemoveRoleFromInstanceProfileOperationRequest
{
    public required ActionRemoveRoleFromInstanceProfileRequest Body { get; init; }
}
