using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record GroupDetail
{
    /// <summary>
    /// The path to the group. For more information about paths, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Path")]
    public string? Path { get; init; }

    /// <summary>
    /// The friendly name that identifies the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupName")]
    public string? GroupName { get; init; }

    /// <summary>
    /// The stable and unique string identifying the group. For more information about IDs, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupId")]
    public string? GroupId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The date and time, in ISO 8601 date-time format, when the group was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// A list of the inline policies embedded in the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupPolicyList")]
    public IReadOnlyList<PolicyDetail>? GroupPolicyList { get; init; }

    /// <summary>
    /// A list of the managed policies attached to the group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachedManagedPolicies")]
    public IReadOnlyList<AttachedPolicy>? AttachedManagedPolicies { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GroupDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Path.ValueEquals(other.Path)
            && GroupName.ValueEquals(other.GroupName)
            && GroupId.ValueEquals(other.GroupId)
            && Arn.ValueEquals(other.Arn)
            && CreateDate.ValueEquals(other.CreateDate)
            && GroupPolicyList.ValueEquals(other.GroupPolicyList)
            && AttachedManagedPolicies.ValueEquals(other.AttachedManagedPolicies)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Path);
        hash.AddValue(GroupName);
        hash.AddValue(GroupId);
        hash.AddValue(Arn);
        hash.AddValue(CreateDate);
        hash.AddValue(GroupPolicyList);
        hash.AddValue(AttachedManagedPolicies);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
