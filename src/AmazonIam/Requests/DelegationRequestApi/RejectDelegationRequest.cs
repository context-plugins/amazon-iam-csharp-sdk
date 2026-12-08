using AmazonIam.Models;

namespace AmazonIam.Requests.DelegationRequestApi;

/// <summary>
/// The inputs of the RejectDelegationRequest operation.
/// </summary>
public sealed record RejectDelegationRequest
{
    public required ActionRejectDelegationRequestRequest Body { get; init; }
}
