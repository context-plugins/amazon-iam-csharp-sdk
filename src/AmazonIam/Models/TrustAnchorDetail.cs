using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record TrustAnchorDetail
{
    /// <summary>
    /// The unique identifier of the trust anchor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trustAnchorId")]
    public string? TrustAnchorId { get; init; }

    /// <summary>
    /// The ARN of the trust anchor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trustAnchorArn")]
    public string? TrustAnchorArn { get; init; }

    /// <summary>
    /// The name of the trust anchor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public Source? Source { get; init; }

    /// <summary>
    /// Indicates whether the trust anchor is enabled.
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
    /// The ISO-8601 timestamp when the trust anchor was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The ISO-8601 timestamp when the trust anchor was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// A list of notification settings to be associated to the trust anchor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notificationSettings")]
    public IReadOnlyList<NotificationSettingDetail>? NotificationSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TrustAnchorDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TrustAnchorId.ValueEquals(other.TrustAnchorId)
            && TrustAnchorArn.ValueEquals(other.TrustAnchorArn)
            && Name.ValueEquals(other.Name)
            && Source.ValueEquals(other.Source)
            && Enabled.ValueEquals(other.Enabled)
            && CrlDpRevocationEnabled.ValueEquals(other.CrlDpRevocationEnabled)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && NotificationSettings.ValueEquals(other.NotificationSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TrustAnchorId);
        hash.AddValue(TrustAnchorArn);
        hash.AddValue(Name);
        hash.AddValue(Source);
        hash.AddValue(Enabled);
        hash.AddValue(CrlDpRevocationEnabled);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(NotificationSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
