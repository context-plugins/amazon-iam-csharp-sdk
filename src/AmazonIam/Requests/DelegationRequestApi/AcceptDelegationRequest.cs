using AmazonIam.Models;

namespace AmazonIam.Requests.DelegationRequestApi;

/// <summary>
/// The inputs of the AcceptDelegationRequest operation.
/// </summary>
public sealed record AcceptDelegationRequest
{
    public required ActionAcceptDelegationRequestRequest Body { get; init; }
}
