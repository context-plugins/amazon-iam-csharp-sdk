using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record GetSamlProviderResponse
{
    /// <summary>
    /// The unique identifier assigned to the SAML provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SAMLProviderUUID")]
    public string? SamlProviderUuid { get; init; }

    /// <summary>
    /// The XML metadata document that includes information about an identity provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SAMLMetadataDocument")]
    public string? SamlMetadataDocument { get; init; }

    /// <summary>
    /// The date and time when the SAML provider was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// The expiration date and time for the SAML provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidUntil")]
    public DateTimeOffset? ValidUntil { get; init; }

    /// <summary>
    /// A list of tags that are attached to the specified IAM SAML provider. The returned list of tags is sorted by tag key. For more information about tagging, see Tagging IAM resources in the IAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Specifies the encryption setting for the SAML provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssertionEncryptionMode")]
    public AssertionEncryptionMode? AssertionEncryptionMode { get; init; }

    /// <summary>
    /// The private key metadata for the SAML provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateKeyList")]
    public IReadOnlyList<SamlPrivateKey>? PrivateKeyList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetSamlProviderResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SamlProviderUuid.ValueEquals(other.SamlProviderUuid)
            && SamlMetadataDocument.ValueEquals(other.SamlMetadataDocument)
            && CreateDate.ValueEquals(other.CreateDate)
            && ValidUntil.ValueEquals(other.ValidUntil)
            && Tags.ValueEquals(other.Tags)
            && AssertionEncryptionMode.ValueEquals(other.AssertionEncryptionMode)
            && PrivateKeyList.ValueEquals(other.PrivateKeyList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SamlProviderUuid);
        hash.AddValue(SamlMetadataDocument);
        hash.AddValue(CreateDate);
        hash.AddValue(ValidUntil);
        hash.AddValue(Tags);
        hash.AddValue(AssertionEncryptionMode);
        hash.AddValue(PrivateKeyList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
