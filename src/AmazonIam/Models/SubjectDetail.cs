using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record SubjectDetail
{
    /// <summary>
    /// The ARN of the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subjectArn")]
    public string? SubjectArn { get; init; }

    /// <summary>
    /// The id of the resource
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("subjectId")]
    public string? SubjectId { get; init; }

    /// <summary>
    /// The enabled status of the subject.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The x509 principal identifier of the authenticating certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("x509Subject")]
    public string? X509Subject { get; init; }

    /// <summary>
    /// The ISO-8601 timestamp of the last time this subject requested temporary session credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastSeenAt")]
    public string? LastSeenAt { get; init; }

    /// <summary>
    /// The ISO-8601 timestamp when the subject was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The ISO-8601 timestamp when the subject was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// The temporary session credentials vended at the last authenticating call with this subject.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentials")]
    public IReadOnlyList<CredentialSummary>? Credentials { get; init; }

    /// <summary>
    /// The specified instance properties associated with the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceProperties")]
    public IReadOnlyList<InstanceProperty>? InstanceProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SubjectDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubjectArn.ValueEquals(other.SubjectArn)
            && SubjectId.ValueEquals(other.SubjectId)
            && Enabled.ValueEquals(other.Enabled)
            && X509Subject.ValueEquals(other.X509Subject)
            && LastSeenAt.ValueEquals(other.LastSeenAt)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Credentials.ValueEquals(other.Credentials)
            && InstanceProperties.ValueEquals(other.InstanceProperties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubjectArn);
        hash.AddValue(SubjectId);
        hash.AddValue(Enabled);
        hash.AddValue(X509Subject);
        hash.AddValue(LastSeenAt);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Credentials);
        hash.AddValue(InstanceProperties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
