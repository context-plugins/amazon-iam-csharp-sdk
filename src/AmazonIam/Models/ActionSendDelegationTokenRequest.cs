using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionSendDelegationTokenRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "SendDelegationToken";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-08";

    /// <summary>
    /// The unique identifier of the delegation request for which to send the token.
    /// </summary>
    [JsonPropertyName("DelegationRequestId")]
    public required string DelegationRequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
