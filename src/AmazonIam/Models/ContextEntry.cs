using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record ContextEntry
{
    /// <summary>
    /// The full name of a condition context key, including the service prefix. For example, aws:SourceIp or s3:VersionId.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContextKeyName")]
    public string? ContextKeyName { get; init; }

    /// <summary>
    /// The value (or values, if the condition context key supports multiple values) to provide to the simulation when the key is referenced by a Condition element in an input policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContextKeyValues")]
    public IReadOnlyList<string>? ContextKeyValues { get; init; }

    /// <summary>
    /// The data type of the value (or values) specified in the ContextKeyValues parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContextKeyType")]
    public ContextKeyType? ContextKeyType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContextEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ContextKeyName.ValueEquals(other.ContextKeyName)
            && ContextKeyValues.ValueEquals(other.ContextKeyValues)
            && ContextKeyType.ValueEquals(other.ContextKeyType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ContextKeyName);
        hash.AddValue(ContextKeyValues);
        hash.AddValue(ContextKeyType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
