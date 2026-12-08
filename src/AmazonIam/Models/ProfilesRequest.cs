using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ProfilesRequest
{
    /// <summary>
    /// The name of the profile.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unused, saved for future use. Will likely specify whether instance properties are required in temporary credential requests with this profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requireInstanceProperties")]
    public bool? RequireInstanceProperties { get; init; }

    /// <summary>
    /// A session policy that applies to the trust boundary of the vended session credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionPolicy")]
    public string? SessionPolicy { get; init; }

    /// <summary>
    /// A list of IAM roles that this profile can assume in a temporary credential request.
    /// </summary>
    [JsonPropertyName("roleArns")]
    public required IReadOnlyList<string> RoleArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of managed policy ARNs that apply to the vended session credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedPolicyArns")]
    public IReadOnlyList<string>? ManagedPolicyArns { get; init; }

    /// <summary>
    /// Used to determine how long sessions vended using this profile are valid for. See the Expiration section of the CreateSession API documentation page for more details. In requests, if this value is not provided, the default value will be 3600.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("durationSeconds")]
    public int? DurationSeconds { get; init; }

    /// <summary>
    /// Specifies whether the profile is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The tags to attach to the profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<RolesanywhereTag>? Tags { get; init; }

    /// <summary>
    /// Used to determine if a custom role session name will be accepted in a temporary credential request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("acceptRoleSessionName")]
    public bool? AcceptRoleSessionName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProfilesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && RequireInstanceProperties.ValueEquals(other.RequireInstanceProperties)
            && SessionPolicy.ValueEquals(other.SessionPolicy)
            && RoleArns.ValueEquals(other.RoleArns)
            && ManagedPolicyArns.ValueEquals(other.ManagedPolicyArns)
            && DurationSeconds.ValueEquals(other.DurationSeconds)
            && Enabled.ValueEquals(other.Enabled)
            && Tags.ValueEquals(other.Tags)
            && AcceptRoleSessionName.ValueEquals(other.AcceptRoleSessionName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(RequireInstanceProperties);
        hash.AddValue(SessionPolicy);
        hash.AddValue(RoleArns);
        hash.AddValue(ManagedPolicyArns);
        hash.AddValue(DurationSeconds);
        hash.AddValue(Enabled);
        hash.AddValue(Tags);
        hash.AddValue(AcceptRoleSessionName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
