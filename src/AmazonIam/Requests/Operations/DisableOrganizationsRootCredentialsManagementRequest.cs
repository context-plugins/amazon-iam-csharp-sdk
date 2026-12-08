using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the DisableOrganizationsRootCredentialsManagement operation.
/// </summary>
public sealed record DisableOrganizationsRootCredentialsManagementRequest
{
    public required ActionDisableOrganizationsRootCredentialsManagementRequest Body { get; init; }
}
