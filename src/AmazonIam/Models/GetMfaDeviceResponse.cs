using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record GetMfaDeviceResponse
{
    /// <summary>
    /// The friendly name identifying the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserName")]
    public string? UserName { get; init; }

    /// <summary>
    /// Serial number that uniquely identifies the MFA device. For this API, we only accept FIDO security key ARNs.
    /// </summary>
    [JsonPropertyName("SerialNumber")]
    public required string SerialNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date that a specified user's MFA device was first enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableDate")]
    public DateTimeOffset? EnableDate { get; init; }

    /// <summary>
    /// The certifications of a specified user's MFA device. We currently provide FIPS-140-2, FIPS-140-3, and FIDO certification levels obtained from FIDO Alliance Metadata Service (MDS).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Certifications")]
    public IReadOnlyDictionary<string, string>? Certifications
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetMfaDeviceResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserName.ValueEquals(other.UserName)
            && SerialNumber.ValueEquals(other.SerialNumber)
            && EnableDate.ValueEquals(other.EnableDate)
            && Certifications.ValueEquals(other.Certifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserName);
        hash.AddValue(SerialNumber);
        hash.AddValue(EnableDate);
        hash.AddValue(Certifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
