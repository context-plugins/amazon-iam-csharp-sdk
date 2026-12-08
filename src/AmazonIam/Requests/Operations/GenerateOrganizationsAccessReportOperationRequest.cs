using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GenerateOrganizationsAccessReport operation.
/// </summary>
public sealed record GenerateOrganizationsAccessReportOperationRequest
{
    public required ActionGenerateOrganizationsAccessReportRequest Body { get; init; }
}
