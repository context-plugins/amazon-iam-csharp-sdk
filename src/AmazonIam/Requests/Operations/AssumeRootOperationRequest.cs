using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the AssumeRoot operation.
/// </summary>
public sealed record AssumeRootOperationRequest
{
    public required ActionAssumeRootRequest Body { get; init; }
}
