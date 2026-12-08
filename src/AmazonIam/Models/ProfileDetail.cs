using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ProfileDetail
{
    /// <summary>
    /// The unique identifier of the profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profileId")]
    public string? ProfileId { get; init; }

    /// <summary>
    /// The ARN of the profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profileArn")]
    public string? ProfileArn { get; init; }

    /// <summary>
    /// The name of the profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Unused, saved for future use. Will likely specify whether instance properties are required in temporary credential requests with this profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requireInstanceProperties")]
    public bool? RequireInstanceProperties { get; init; }

    /// <summary>
    /// Indicates whether the profile is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The Amazon Web Services account that created the profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// A session policy that applies to the trust boundary of the vended session credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionPolicy")]
    public string? SessionPolicy { get; init; }

    /// <summary>
    /// A list of IAM roles that this profile can assume in a temporary credential request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArns")]
    public IReadOnlyList<string>? RoleArns { get; init; }

    /// <summary>
    /// A list of managed policy ARNs that apply to the vended session credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedPolicyArns")]
    public IReadOnlyList<string>? ManagedPolicyArns { get; init; }

    /// <summary>
    /// The ISO-8601 timestamp when the profile was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public string? CreatedAt { get; init; }

    /// <summary>
    /// The ISO-8601 timestamp when the profile was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public string? UpdatedAt { get; init; }

    /// <summary>
    /// Used to determine how long sessions vended using this profile are valid for. See the Expiration section of the CreateSession API documentation page for more details. In requests, if this value is not provided, the default value will be 3600.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("durationSeconds")]
    public int? DurationSeconds { get; init; }

    /// <summary>
    /// Used to determine if a custom role session name will be accepted in a temporary credential request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceptRoleSessionName")]
    public bool? AcceptRoleSessionName { get; init; }

    /// <summary>
    /// A mapping applied to the authenticating end-entity certificate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributeMappings")]
    public IReadOnlyList<AttributeMapping>? AttributeMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProfileDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProfileId.ValueEquals(other.ProfileId)
            && ProfileArn.ValueEquals(other.ProfileArn)
            && Name.ValueEquals(other.Name)
            && RequireInstanceProperties.ValueEquals(other.RequireInstanceProperties)
            && Enabled.ValueEquals(other.Enabled)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && SessionPolicy.ValueEquals(other.SessionPolicy)
            && RoleArns.ValueEquals(other.RoleArns)
            && ManagedPolicyArns.ValueEquals(other.ManagedPolicyArns)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && DurationSeconds.ValueEquals(other.DurationSeconds)
            && AcceptRoleSessionName.ValueEquals(other.AcceptRoleSessionName)
            && AttributeMappings.ValueEquals(other.AttributeMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProfileId);
        hash.AddValue(ProfileArn);
        hash.AddValue(Name);
        hash.AddValue(RequireInstanceProperties);
        hash.AddValue(Enabled);
        hash.AddValue(CreatedBy);
        hash.AddValue(SessionPolicy);
        hash.AddValue(RoleArns);
        hash.AddValue(ManagedPolicyArns);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(DurationSeconds);
        hash.AddValue(AcceptRoleSessionName);
        hash.AddValue(AttributeMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
