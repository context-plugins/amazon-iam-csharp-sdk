using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetSessionToken operation.
/// </summary>
public sealed record GetSessionTokenOperationRequest
{
    public required ActionGetSessionTokenRequest Body { get; init; }
}
