using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record AttributeMapping
{
    /// <summary>
    /// Fields (x509Subject, x509Issuer and x509SAN) within X.509 certificates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("certificateField")]
    public string? CertificateField { get; init; }

    /// <summary>
    /// A list of mapping entries for every supported specifier or sub-field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mappingRules")]
    public IReadOnlyList<MappingRule>? MappingRules { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AttributeMapping? other)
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
