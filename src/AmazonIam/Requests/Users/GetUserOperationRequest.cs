using AmazonIam.Models;

namespace AmazonIam.Requests.Users;

/// <summary>
/// The inputs of the GetUser operation.
/// </summary>
public sealed record GetUserOperationRequest
{
    public required ActionGetUserRequest Body { get; init; }
}
