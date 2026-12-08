using AmazonIam.Models;

namespace AmazonIam.Requests.InstanceProfileApi;

/// <summary>
/// The inputs of the DeleteInstanceProfile operation.
/// </summary>
public sealed record DeleteInstanceProfileOperationRequest
{
    public required ActionDeleteInstanceProfileRequest Body { get; init; }
}
