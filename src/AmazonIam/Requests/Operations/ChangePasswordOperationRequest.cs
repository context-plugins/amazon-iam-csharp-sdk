using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ChangePassword operation.
/// </summary>
public sealed record ChangePasswordOperationRequest
{
    public required ActionChangePasswordRequest Body { get; init; }
}
