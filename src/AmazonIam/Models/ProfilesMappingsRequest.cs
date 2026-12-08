using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ProfilesMappingsRequest
{
    /// <summary>
    /// Fields (x509Subject, x509Issuer and x509SAN) within X.509 certificates.
    /// </summary>
    [JsonPropertyName("certificateField")]
    public required string CertificateField
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of mapping entries for every supported specifier or sub-field.
    /// </summary>
    [JsonPropertyName("mappingRules")]
    public required IReadOnlyList<MappingRule> MappingRules
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProfilesMappingsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CertificateField.ValueEquals(other.CertificateField)
            && MappingRules.ValueEquals(other.MappingRules)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CertificateField);
        hash.AddValue(MappingRules);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
