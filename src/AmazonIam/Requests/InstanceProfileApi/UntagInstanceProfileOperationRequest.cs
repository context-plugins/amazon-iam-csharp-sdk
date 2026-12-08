using AmazonIam.Models;

namespace AmazonIam.Requests.InstanceProfileApi;

/// <summary>
/// The inputs of the UntagInstanceProfile operation.
/// </summary>
public sealed record UntagInstanceProfileOperationRequest
{
    public required ActionUntagInstanceProfileRequest Body { get; init; }
}
