using AmazonIam.Models;

namespace AmazonIam.Requests.Operations;

/// <summary>
/// The inputs of the DeactivateMfaDevice operation.
/// </summary>
public sealed record DeactivateMfaDeviceOperationRequest
{
    public required ActionDeactivateMfaDeviceRequest Body { get; init; }
}
