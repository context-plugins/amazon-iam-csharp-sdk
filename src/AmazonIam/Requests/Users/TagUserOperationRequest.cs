using AmazonIam.Models;

namespace AmazonIam.Requests.Users;

/// <summary>
/// The inputs of the TagUser operation.
/// </summary>
public sealed record TagUserOperationRequest
{
    public required ActionTagUserRequest Body { get; init; }
}
