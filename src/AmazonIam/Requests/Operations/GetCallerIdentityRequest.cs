using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetCallerIdentity operation.
/// </summary>
public sealed record GetCallerIdentityRequest
{
    public required ActionGetCallerIdentityRequest Body { get; init; }
}
