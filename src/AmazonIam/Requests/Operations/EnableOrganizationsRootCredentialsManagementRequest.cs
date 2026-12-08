using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the EnableOrganizationsRootCredentialsManagement operation.
/// </summary>
public sealed record EnableOrganizationsRootCredentialsManagementRequest
{
    public required ActionEnableOrganizationsRootCredentialsManagementRequest Body { get; init; }
}
