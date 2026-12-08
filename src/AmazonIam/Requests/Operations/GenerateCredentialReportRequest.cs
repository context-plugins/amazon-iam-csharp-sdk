using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GenerateCredentialReport operation.
/// </summary>
public sealed record GenerateCredentialReportRequest
{
    public required ActionGenerateCredentialReportRequest Body { get; init; }
}
