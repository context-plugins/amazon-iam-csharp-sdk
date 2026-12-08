using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetCredentialReport operation.
/// </summary>
public sealed record GetCredentialReportRequest
{
    public required ActionGetCredentialReportRequest Body { get; init; }
}
