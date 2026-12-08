using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record CreateVirtualMfaDeviceResponse
{
    [JsonPropertyName("VirtualMFADevice")]
    public required VirtualMfaDevice VirtualMfaDevice
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
