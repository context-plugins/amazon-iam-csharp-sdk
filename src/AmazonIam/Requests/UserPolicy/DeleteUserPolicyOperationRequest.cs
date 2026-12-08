using AmazonIam.Models;

namespace AmazonIam.Requests.UserPolicy;

/// <summary>
/// The inputs of the DeleteUserPolicy operation.
/// </summary>
public sealed record DeleteUserPolicyOperationRequest
{
    public required ActionDeleteUserPolicyRequest Body { get; init; }
}
