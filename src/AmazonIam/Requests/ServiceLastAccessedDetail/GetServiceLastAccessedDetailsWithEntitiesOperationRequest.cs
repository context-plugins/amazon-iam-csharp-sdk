using AmazonIam.Models;

namespace AmazonIam.Requests.ServiceLastAccessedDetail;

/// <summary>
/// The inputs of the GetServiceLastAccessedDetailsWithEntities operation.
/// </summary>
public sealed record GetServiceLastAccessedDetailsWithEntitiesOperationRequest
{
    public required ActionGetServiceLastAccessedDetailsWithEntitiesRequest Body { get; init; }
}
