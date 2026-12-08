using AmazonIam.Models;

namespace AmazonIam.Requests.InstanceProfileApi;

/// <summary>
/// The inputs of the ListInstanceProfilesForRole operation.
/// </summary>
public sealed record ListInstanceProfilesForRoleOperationRequest
{
    public required ActionListInstanceProfilesForRoleRequest Body { get; init; }
}
