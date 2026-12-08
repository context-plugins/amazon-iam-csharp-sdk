using AmazonIam.Models;

namespace AmazonIam.Requests.DelegationRequestApi;

/// <summary>
/// The inputs of the GetDelegationRequest operation.
/// </summary>
public sealed record GetDelegationRequest
{
    public required ActionGetDelegationRequestRequest Body { get; init; }
}
