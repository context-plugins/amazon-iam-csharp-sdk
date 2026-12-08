using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record MfaDevice
{
    /// <summary>
    /// The user with whom the MFA device is associated.
    /// </summary>
    [JsonPropertyName("UserName")]
    public required string UserName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The serial number that uniquely identifies the MFA device. For virtual MFA devices, the serial number is the device ARN.
    /// </summary>
    [JsonPropertyName("SerialNumber")]
    public required string SerialNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date when the MFA device was enabled for the user.
    /// </summary>
    [JsonPropertyName("EnableDate")]
    public required DateTimeOffset EnableDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
