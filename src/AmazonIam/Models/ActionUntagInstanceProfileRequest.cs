using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionUntagInstanceProfileRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "UntagInstanceProfile";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2010-05-08";

    /// <summary>
    /// The name of the IAM instance profile from which you want to remove tags. This parameter allows (through its regex pattern) a string of characters consisting of upper and lowercase alphanumeric characters with no spaces. You can also include any of the following characters: _+=,.@-
    /// </summary>
    [JsonPropertyName("InstanceProfileName")]
    public required string InstanceProfileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of key names as a simple array of strings. The tags with matching keys are removed from the specified instance profile.
    /// </summary>
    [JsonPropertyName("TagKeys")]
    public required IReadOnlyList<string> TagKeys
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionUntagInstanceProfileRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && InstanceProfileName.ValueEquals(other.InstanceProfileName)
            && TagKeys.ValueEquals(other.TagKeys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(InstanceProfileName);
        hash.AddValue(TagKeys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
