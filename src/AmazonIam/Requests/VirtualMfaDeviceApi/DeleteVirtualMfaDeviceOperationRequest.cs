using AmazonIam.Models;

namespace AmazonIam.Requests.VirtualMfaDeviceApi;

/// <summary>
/// The inputs of the DeleteVirtualMfaDevice operation.
/// </summary>
public sealed record DeleteVirtualMfaDeviceOperationRequest
{
    public required ActionDeleteVirtualMfaDeviceRequest Body { get; init; }
}
