using AmazonIam.Models;

namespace AmazonIam.Requests.MfaDeviceApi;

/// <summary>
/// The inputs of the ListMfaDevices operation.
/// </summary>
public sealed record ListMfaDevicesOperationRequest
{
    public required ActionListMfaDevicesRequest Body { get; init; }
}
