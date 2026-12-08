using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionAssociateDelegationRequestRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "AssociateDelegationRequest";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-08";

    /// <summary>
    /// The unique identifier of the delegation request to associate.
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
