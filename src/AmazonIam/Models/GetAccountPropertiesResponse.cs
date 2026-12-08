using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record GetAccountPropertiesResponse
{
    /// <summary>
    /// A map of account property key-value pairs. Keys are in the format Namespace/PropertyName.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Properties")]
    public IReadOnlyDictionary<string, string>? Properties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetAccountPropertiesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Properties.ValueEquals(other.Properties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Properties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
