using AmazonIam.Models;

namespace AmazonIam.Requests.AccessKeys;

/// <summary>
/// The inputs of the ListAccessKeys operation.
/// </summary>
public sealed record ListAccessKeysOperationRequest
{
    public required ActionListAccessKeysRequest Body { get; init; }
}
