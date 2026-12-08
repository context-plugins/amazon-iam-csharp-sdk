using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the ResyncMfaDevice operation.
/// </summary>
public sealed record ResyncMfaDeviceOperationRequest
{
    public required ActionResyncMfaDeviceRequest Body { get; init; }
}
