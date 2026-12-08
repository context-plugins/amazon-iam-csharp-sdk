using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionDecodeAuthorizationMessageRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DecodeAuthorizationMessage";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2011-06-15";

    /// <summary>
    /// The encoded message that was returned with the response.
    /// </summary>
    [JsonPropertyName("EncodedMessage")]
    public required string EncodedMessage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
