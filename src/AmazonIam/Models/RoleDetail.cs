using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record RoleDetail
{
    /// <summary>
    /// The path to the role. For more information about paths, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Path")]
    public string? Path { get; init; }

    /// <summary>
    /// The friendly name that identifies the role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleName")]
    public string? RoleName { get; init; }

    /// <summary>
    /// The stable and unique string identifying the role. For more information about IDs, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleId")]
    public string? RoleId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The date and time, in ISO 8601 date-time format, when the role was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// The trust policy that grants permission to assume the role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssumeRolePolicyDocument")]
    public string? AssumeRolePolicyDocument { get; init; }

    /// <summary>
    /// A list of instance profiles that contain this role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceProfileList")]
    public IReadOnlyList<InstanceProfile>? InstanceProfileList { get; init; }

    /// <summary>
    /// A list of inline policies embedded in the role. These policies are the role's access (permissions) policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RolePolicyList")]
    public IReadOnlyList<PolicyDetail>? RolePolicyList { get; init; }

    /// <summary>
    /// A list of managed policies attached to the role. These policies are the role's access (permissions) policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachedManagedPolicies")]
    public IReadOnlyList<AttachedPolicy>? AttachedManagedPolicies { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PermissionsBoundary")]
    public AttachedPermissionsBoundary? PermissionsBoundary { get; init; }

    /// <summary>
    /// A list of tags that are attached to the role. For more information about tagging, see Tagging IAM resources in the IAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleLastUsed")]
    public RoleLastUsed? RoleLastUsed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RoleDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Path.ValueEquals(other.Path)
            && RoleName.ValueEquals(other.RoleName)
            && RoleId.ValueEquals(other.RoleId)
            && Arn.ValueEquals(other.Arn)
            && CreateDate.ValueEquals(other.CreateDate)
            && AssumeRolePolicyDocument.ValueEquals(other.AssumeRolePolicyDocument)
            && InstanceProfileList.ValueEquals(other.InstanceProfileList)
            && RolePolicyList.ValueEquals(other.RolePolicyList)
            && AttachedManagedPolicies.ValueEquals(other.AttachedManagedPolicies)
            && PermissionsBoundary.ValueEquals(other.PermissionsBoundary)
            && Tags.ValueEquals(other.Tags)
            && RoleLastUsed.ValueEquals(other.RoleLastUsed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Path);
        hash.AddValue(RoleName);
        hash.AddValue(RoleId);
        hash.AddValue(Arn);
        hash.AddValue(CreateDate);
        hash.AddValue(AssumeRolePolicyDocument);
        hash.AddValue(InstanceProfileList);
        hash.AddValue(RolePolicyList);
        hash.AddValue(AttachedManagedPolicies);
        hash.AddValue(PermissionsBoundary);
        hash.AddValue(Tags);
        hash.AddValue(RoleLastUsed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
