using AmazonIam.Models;

namespace AmazonIam.Requests.Users;

/// <summary>
/// The inputs of the DeleteUser operation.
/// </summary>
public sealed record DeleteUserOperationRequest
{
    public required ActionDeleteUserRequest Body { get; init; }
}
