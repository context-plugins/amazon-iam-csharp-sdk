using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record InlinePolicy
{
    /// <summary>
    /// The name of the inline policy.
    /// </summary>
    [JsonPropertyName("PolicyName")]
    public required string PolicyName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The inline policy document.
    /// </summary>
    [JsonPropertyName("PolicyDocument")]
    public required string PolicyDocument
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
