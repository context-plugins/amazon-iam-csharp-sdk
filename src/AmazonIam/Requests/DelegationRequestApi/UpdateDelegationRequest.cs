using AmazonIam.Models;

namespace AmazonIam.Requests.DelegationRequestApi;

/// <summary>
/// The inputs of the UpdateDelegationRequest operation.
/// </summary>
public sealed record UpdateDelegationRequest
{
    public required ActionUpdateDelegationRequestRequest Body { get; init; }
}
