using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ResetNotificationsSettingsRequest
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
    /// A list of notification setting keys to reset. A notification setting key includes the event and the channel.
    /// </summary>
    [JsonPropertyName("notificationSettingKeys")]
    public required IReadOnlyList<NotificationSettingKey> NotificationSettingKeys
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResetNotificationsSettingsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TrustAnchorId.ValueEquals(other.TrustAnchorId)
            && NotificationSettingKeys.ValueEquals(other.NotificationSettingKeys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TrustAnchorId);
        hash.AddValue(NotificationSettingKeys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
