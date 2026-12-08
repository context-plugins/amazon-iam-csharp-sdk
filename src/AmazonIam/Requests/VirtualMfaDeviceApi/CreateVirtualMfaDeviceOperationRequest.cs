using AmazonIam.Models;

namespace AmazonIam.Requests.VirtualMfaDeviceApi;

/// <summary>
/// The inputs of the CreateVirtualMfaDevice operation.
/// </summary>
public sealed record CreateVirtualMfaDeviceOperationRequest
{
    public required ActionCreateVirtualMfaDeviceRequest Body { get; init; }
}
