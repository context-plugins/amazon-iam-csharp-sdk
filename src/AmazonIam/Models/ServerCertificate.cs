using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ServerCertificate
{
    [JsonPropertyName("ServerCertificateMetadata")]
    public required ServerCertificateMetadata ServerCertificateMetadata
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The contents of the public key certificate.
    /// </summary>
    [JsonPropertyName("CertificateBody")]
    public required string CertificateBody
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The contents of the public key certificate chain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CertificateChain")]
    public string? CertificateChain { get; init; }

    /// <summary>
    /// A list of tags that are attached to the server certificate. For more information about tagging, see Tagging IAM resources in the IAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServerCertificate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServerCertificateMetadata.ValueEquals(other.ServerCertificateMetadata)
            && CertificateBody.ValueEquals(other.CertificateBody)
            && CertificateChain.ValueEquals(other.CertificateChain)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServerCertificateMetadata);
        hash.AddValue(CertificateBody);
        hash.AddValue(CertificateChain);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
