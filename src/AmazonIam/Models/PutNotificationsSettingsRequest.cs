using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record PutNotificationsSettingsRequest
{
    /// <summary>
    /// The unique identifier of the trust anchor.
    /// </summary>
    [JsonPropertyName("trustAnchorId")]
    public required string TrustAnchorId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of notification settings to be associated to the trust anchor.
    /// </summary>
    [JsonPropertyName("notificationSettings")]
    public required IReadOnlyList<NotificationSetting> NotificationSettings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutNotificationsSettingsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TrustAnchorId.ValueEquals(other.TrustAnchorId)
            && NotificationSettings.ValueEquals(other.NotificationSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TrustAnchorId);
        hash.AddValue(NotificationSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
