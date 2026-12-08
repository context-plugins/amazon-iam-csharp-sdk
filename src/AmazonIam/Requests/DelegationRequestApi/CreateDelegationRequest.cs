using AmazonIam.Models;

namespace AmazonIam.Requests.DelegationRequestApi;

/// <summary>
/// The inputs of the CreateDelegationRequest operation.
/// </summary>
public sealed record CreateDelegationRequest
{
    public required ActionCreateDelegationRequestRequest Body { get; init; }
}
