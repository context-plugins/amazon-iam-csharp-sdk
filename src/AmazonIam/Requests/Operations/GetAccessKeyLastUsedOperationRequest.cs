using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetAccessKeyLastUsed operation.
/// </summary>
public sealed record GetAccessKeyLastUsedOperationRequest
{
    public required ActionGetAccessKeyLastUsedRequest Body { get; init; }
}
