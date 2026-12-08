using AmazonIam.Models;

namespace AmazonIam.Requests.VirtualMfaDeviceApi;

/// <summary>
/// The inputs of the ListVirtualMfaDevices operation.
/// </summary>
public sealed record ListVirtualMfaDevicesOperationRequest
{
    public required ActionListVirtualMfaDevicesRequest Body { get; init; }
}
