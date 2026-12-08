using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record MappingRule
{
    /// <summary>
    /// Specifier within a certificate field, such as CN, OU, or UID from the Subject field.
    /// </summary>
    [JsonPropertyName("specifier")]
    public required string Specifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
