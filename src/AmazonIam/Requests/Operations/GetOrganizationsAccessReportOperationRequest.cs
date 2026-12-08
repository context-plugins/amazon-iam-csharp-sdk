using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetOrganizationsAccessReport operation.
/// </summary>
public sealed record GetOrganizationsAccessReportOperationRequest
{
    public required ActionGetOrganizationsAccessReportRequest Body { get; init; }
}
