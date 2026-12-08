using AmazonIam.Models;

namespace AmazonIam.Requests.InstanceProfileApi;

/// <summary>
/// The inputs of the GetInstanceProfile operation.
/// </summary>
public sealed record GetInstanceProfileOperationRequest
{
    public required ActionGetInstanceProfileRequest Body { get; init; }
}
