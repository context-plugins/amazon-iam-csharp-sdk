using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record RejectDelegationRequestRequest
{
    /// <summary>
    /// The unique identifier of the delegation request to reject.
    /// </summary>
    [JsonPropertyName("DelegationRequestId")]
    public required string DelegationRequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional notes explaining the reason for rejecting the delegation request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Notes")]
    public string? Notes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
