using AmazonIam.Models;

namespace AmazonIam.Requests.Users;

/// <summary>
/// The inputs of the UpdateUser operation.
/// </summary>
public sealed record UpdateUserOperationRequest
{
    public required ActionUpdateUserRequest Body { get; init; }
}
