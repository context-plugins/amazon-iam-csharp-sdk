using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionGetDelegatedAccessTokenRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "GetDelegatedAccessToken";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2011-06-15";

    /// <summary>
    /// The token to exchange for temporary Amazon Web Services credentials. This token must be valid and unexpired at the time of the request.
    /// </summary>
    [JsonPropertyName("TradeInToken")]
    public required string TradeInToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
