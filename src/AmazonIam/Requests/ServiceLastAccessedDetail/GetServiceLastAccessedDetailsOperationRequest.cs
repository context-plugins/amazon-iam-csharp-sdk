using AmazonIam.Models;

namespace AmazonIam.Requests.ServiceLastAccessedDetail;

/// <summary>
/// The inputs of the GetServiceLastAccessedDetails operation.
/// </summary>
public sealed record GetServiceLastAccessedDetailsOperationRequest
{
    public required ActionGetServiceLastAccessedDetailsRequest Body { get; init; }
}
