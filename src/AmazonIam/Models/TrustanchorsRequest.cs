using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record TrustanchorsRequest
{
    /// <summary>
    /// The name of the trust anchor.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("source")]
    public required Source Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether the trust anchor is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// Specifies whether the trust anchor checks certificate revocation status against CRL distribution points.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("crlDpRevocationEnabled")]
    public bool? CrlDpRevocationEnabled { get; init; }

    /// <summary>
    /// The tags to attach to the trust anchor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<RolesanywhereTag>? Tags { get; init; }

    /// <summary>
    /// A list of notification settings to be associated to the trust anchor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notificationSettings")]
    public IReadOnlyList<NotificationSetting>? NotificationSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TrustanchorsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Source.ValueEquals(other.Source)
            && Enabled.ValueEquals(other.Enabled)
            && CrlDpRevocationEnabled.ValueEquals(other.CrlDpRevocationEnabled)
            && Tags.ValueEquals(other.Tags)
            && NotificationSettings.ValueEquals(other.NotificationSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Source);
        hash.AddValue(Enabled);
        hash.AddValue(CrlDpRevocationEnabled);
        hash.AddValue(Tags);
        hash.AddValue(NotificationSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
