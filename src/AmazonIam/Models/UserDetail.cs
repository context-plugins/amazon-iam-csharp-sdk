using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record UserDetail
{
    /// <summary>
    /// The path to the user. For more information about paths, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Path")]
    public string? Path { get; init; }

    /// <summary>
    /// The friendly name identifying the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserName")]
    public string? UserName { get; init; }

    /// <summary>
    /// The stable and unique string identifying the user. For more information about IDs, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserId")]
    public string? UserId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The date and time, in ISO 8601 date-time format, when the user was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// A list of the inline policies embedded in the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserPolicyList")]
    public IReadOnlyList<PolicyDetail>? UserPolicyList { get; init; }

    /// <summary>
    /// A list of IAM groups that the user is in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupList")]
    public IReadOnlyList<string>? GroupList { get; init; }

    /// <summary>
    /// A list of the managed policies attached to the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachedManagedPolicies")]
    public IReadOnlyList<AttachedPolicy>? AttachedManagedPolicies { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PermissionsBoundary")]
    public AttachedPermissionsBoundary? PermissionsBoundary { get; init; }

    /// <summary>
    /// A list of tags that are associated with the user. For more information about tagging, see Tagging IAM resources in the IAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UserDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Path.ValueEquals(other.Path)
            && UserName.ValueEquals(other.UserName)
            && UserId.ValueEquals(other.UserId)
            && Arn.ValueEquals(other.Arn)
            && CreateDate.ValueEquals(other.CreateDate)
            && UserPolicyList.ValueEquals(other.UserPolicyList)
            && GroupList.ValueEquals(other.GroupList)
            && AttachedManagedPolicies.ValueEquals(other.AttachedManagedPolicies)
            && PermissionsBoundary.ValueEquals(other.PermissionsBoundary)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Path);
        hash.AddValue(UserName);
        hash.AddValue(UserId);
        hash.AddValue(Arn);
        hash.AddValue(CreateDate);
        hash.AddValue(UserPolicyList);
        hash.AddValue(GroupList);
        hash.AddValue(AttachedManagedPolicies);
        hash.AddValue(PermissionsBoundary);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
