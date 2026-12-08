using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ListMfaDeviceTags operation.
/// </summary>
public sealed record ListMfaDeviceTagsOperationRequest
{
    public required ActionListMfaDeviceTagsRequest Body { get; init; }
}
