using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record CrlsRequest
{
    /// <summary>
    /// The name of the certificate revocation list (CRL).
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The x509 v3 specified certificate revocation list (CRL).
    /// </summary>
    [JsonPropertyName("crlData")]
    public required string CrlData
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether the certificate revocation list (CRL) is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// A list of tags to attach to the certificate revocation list (CRL).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<RolesanywhereTag>? Tags { get; init; }

    /// <summary>
    /// The ARN of the TrustAnchor the certificate revocation list (CRL) will provide revocation for.
    /// </summary>
    [JsonPropertyName("trustAnchorArn")]
    public required string TrustAnchorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CrlsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && CrlData.ValueEquals(other.CrlData)
            && Enabled.ValueEquals(other.Enabled)
            && Tags.ValueEquals(other.Tags)
            && TrustAnchorArn.ValueEquals(other.TrustAnchorArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(CrlData);
        hash.AddValue(Enabled);
        hash.AddValue(Tags);
        hash.AddValue(TrustAnchorArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
