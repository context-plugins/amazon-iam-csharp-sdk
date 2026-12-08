using AmazonIam.Models;

namespace AmazonIam.Requests.InstanceProfileApi;

/// <summary>
/// The inputs of the TagInstanceProfile operation.
/// </summary>
public sealed record TagInstanceProfileOperationRequest
{
    public required ActionTagInstanceProfileRequest Body { get; init; }
}
