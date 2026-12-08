using AmazonIam.Models;

namespace AmazonIam.Requests.MfaDeviceApi;

/// <summary>
/// The inputs of the UntagMfaDevice operation.
/// </summary>
public sealed record UntagMfaDeviceOperationRequest
{
    public required ActionUntagMfaDeviceRequest Body { get; init; }
}
