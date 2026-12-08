using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetFederationToken operation.
/// </summary>
public sealed record GetFederationTokenOperationRequest
{
    public required ActionGetFederationTokenRequest Body { get; init; }
}
