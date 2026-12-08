using AmazonIam.Models;

namespace AmazonIam.Requests.ServiceLastAccessedDetail;

/// <summary>
/// The inputs of the GenerateServiceLastAccessedDetails operation.
/// </summary>
public sealed record GenerateServiceLastAccessedDetailsOperationRequest
{
    public required ActionGenerateServiceLastAccessedDetailsRequest Body { get; init; }
}
