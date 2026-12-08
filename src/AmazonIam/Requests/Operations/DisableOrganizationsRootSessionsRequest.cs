using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the DisableOrganizationsRootSessions operation.
/// </summary>
public sealed record DisableOrganizationsRootSessionsRequest
{
    public required ActionDisableOrganizationsRootSessionsRequest Body { get; init; }
}
