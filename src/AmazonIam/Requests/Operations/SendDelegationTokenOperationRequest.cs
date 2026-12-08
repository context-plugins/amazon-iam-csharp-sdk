using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the SendDelegationToken operation.
/// </summary>
public sealed record SendDelegationTokenOperationRequest
{
    public required ActionSendDelegationTokenRequest Body { get; init; }
}
