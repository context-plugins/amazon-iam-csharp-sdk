using AmazonIam.Models;

namespace AmazonIam.Requests.DelegationRequestApi;

/// <summary>
/// The inputs of the ListDelegationRequests operation.
/// </summary>
public sealed record ListDelegationRequestsOperationRequest
{
    public required ActionListDelegationRequestsRequest Body { get; init; }
}
