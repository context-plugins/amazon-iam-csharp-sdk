using AmazonIam.Models;

namespace AmazonIam.Requests.Users;

/// <summary>
/// The inputs of the UntagUser operation.
/// </summary>
public sealed record UntagUserOperationRequest
{
    public required ActionUntagUserRequest Body { get; init; }
}
