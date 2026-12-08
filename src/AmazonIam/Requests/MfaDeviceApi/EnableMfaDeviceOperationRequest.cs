using AmazonIam.Models;

namespace AmazonIam.Requests.MfaDeviceApi;

/// <summary>
/// The inputs of the EnableMfaDevice operation.
/// </summary>
public sealed record EnableMfaDeviceOperationRequest
{
    public required ActionEnableMfaDeviceRequest Body { get; init; }
}
