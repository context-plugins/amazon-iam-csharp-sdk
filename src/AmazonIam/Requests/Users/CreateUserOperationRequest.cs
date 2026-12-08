using AmazonIam.Models;

namespace AmazonIam.Requests.Users;

/// <summary>
/// The inputs of the CreateUser operation.
/// </summary>
public sealed record CreateUserOperationRequest
{
    public required ActionCreateUserRequest Body { get; init; }
}
