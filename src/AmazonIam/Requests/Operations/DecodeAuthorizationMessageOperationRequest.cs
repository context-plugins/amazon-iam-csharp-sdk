using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the DecodeAuthorizationMessage operation.
/// </summary>
public sealed record DecodeAuthorizationMessageOperationRequest
{
    public required ActionDecodeAuthorizationMessageRequest Body { get; init; }
}
