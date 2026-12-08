using AmazonIam.Models;

namespace AmazonIam.Requests.DelegationRequestApi;

/// <summary>
/// The inputs of the AssociateDelegationRequest operation.
/// </summary>
public sealed record AssociateDelegationRequest
{
    public required ActionAssociateDelegationRequestRequest Body { get; init; }
}
