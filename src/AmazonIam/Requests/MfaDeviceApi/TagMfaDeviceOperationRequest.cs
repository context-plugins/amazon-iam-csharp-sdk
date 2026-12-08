using AmazonIam.Models;

namespace AmazonIam.Requests.MfaDeviceApi;

/// <summary>
/// The inputs of the TagMfaDevice operation.
/// </summary>
public sealed record TagMfaDeviceOperationRequest
{
    public required ActionTagMfaDeviceRequest Body { get; init; }
}
