using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetDelegatedAccessToken operation.
/// </summary>
public sealed record GetDelegatedAccessTokenOperationRequest
{
    public required ActionGetDelegatedAccessTokenRequest Body { get; init; }
}
