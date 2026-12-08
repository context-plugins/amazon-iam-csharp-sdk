using AmazonIam.Models;

namespace AmazonIam.Requests.Roles;

/// <summary>
/// The inputs of the TagRole operation.
/// </summary>
public sealed record TagRoleOperationRequest
{
    public required ActionTagRoleRequest Body { get; init; }
}
