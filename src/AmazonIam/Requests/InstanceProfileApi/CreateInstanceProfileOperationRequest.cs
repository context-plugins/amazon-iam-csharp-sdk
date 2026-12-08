using AmazonIam.Models;

namespace AmazonIam.Requests.InstanceProfileApi;

/// <summary>
/// The inputs of the CreateInstanceProfile operation.
/// </summary>
public sealed record CreateInstanceProfileOperationRequest
{
    public required ActionCreateInstanceProfileRequest Body { get; init; }
}
