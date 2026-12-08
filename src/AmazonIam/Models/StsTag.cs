using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record StsTag
{
    /// <summary>
    /// The key for a session tag. You can pass up to 50 session tags. The plain text session tag keys can’t exceed 128 characters. For these and additional limits, see IAM and STS Character Limits in the IAM User Guide.
    /// </summary>
    [JsonPropertyName("Key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value for a session tag. You can pass up to 50 session tags. The plain text session tag values can’t exceed 256 characters. For these and additional limits, see IAM and STS Character Limits in the IAM User Guide.
    /// </summary>
    [JsonPropertyName("Value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
