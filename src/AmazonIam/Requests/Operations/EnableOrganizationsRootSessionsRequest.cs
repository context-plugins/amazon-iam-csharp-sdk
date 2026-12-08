using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the EnableOrganizationsRootSessions operation.
/// </summary>
public sealed record EnableOrganizationsRootSessionsRequest
{
    public required ActionEnableOrganizationsRootSessionsRequest Body { get; init; }
}
