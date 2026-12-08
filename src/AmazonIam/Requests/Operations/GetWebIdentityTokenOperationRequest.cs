using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the GetWebIdentityToken operation.
/// </summary>
public sealed record GetWebIdentityTokenOperationRequest
{
    public required ActionGetWebIdentityTokenRequest Body { get; init; }
}
