using AmazonIam.Models;

namespace AmazonIam.Requests.MfaDeviceApi;

/// <summary>
/// The inputs of the GetMfaDevice operation.
/// </summary>
public sealed record GetMfaDeviceOperationRequest
{
    public required ActionGetMfaDeviceRequest Body { get; init; }
}
