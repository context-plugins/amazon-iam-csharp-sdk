using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ProfileRequest
{
    /// <summary>
    /// The name of the profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProfileRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && SessionPolicy.ValueEquals(other.SessionPolicy)
            && RoleArns.ValueEquals(other.RoleArns)
            && ManagedPolicyArns.ValueEquals(other.ManagedPolicyArns)
            && DurationSeconds.ValueEquals(other.DurationSeconds)
            && AcceptRoleSessionName.ValueEquals(other.AcceptRoleSessionName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(SessionPolicy);
        hash.AddValue(RoleArns);
        hash.AddValue(ManagedPolicyArns);
        hash.AddValue(DurationSeconds);
        hash.AddValue(AcceptRoleSessionName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
