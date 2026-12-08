using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record InstanceProperty
{
    /// <summary>
    /// The ISO-8601 time stamp of when the certificate was last used in a temporary credential request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seenAt")]
    public string? SeenAt { get; init; }

    /// <summary>
    /// A list of instanceProperty objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("properties")]
    public IReadOnlyDictionary<string, string>? Properties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Indicates whether the temporary credential request was successful.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failed")]
    public bool? Failed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceProperty? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SeenAt.ValueEquals(other.SeenAt)
            && Properties.ValueEquals(other.Properties)
            && Failed.ValueEquals(other.Failed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SeenAt);
        hash.AddValue(Properties);
        hash.AddValue(Failed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
