using AmazonIam.Models;

namespace AmazonIam.Requests.InstanceProfileApi;

/// <summary>
/// The inputs of the ListInstanceProfiles operation.
/// </summary>
public sealed record ListInstanceProfilesOperationRequest
{
    public required ActionListInstanceProfilesRequest Body { get; init; }
}
