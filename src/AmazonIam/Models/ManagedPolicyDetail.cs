using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ManagedPolicyDetail
{
    /// <summary>
    /// The friendly name (not ARN) identifying the policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyName")]
    public string? PolicyName { get; init; }

    /// <summary>
    /// The stable and unique string identifying the policy. For more information about IDs, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyId")]
    public string? PolicyId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The path to the policy. For more information about paths, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Path")]
    public string? Path { get; init; }

    /// <summary>
    /// The identifier for the version of the policy that is set as the default (operative) version. For more information about policy versions, see Versioning for managed policies in the IAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultVersionId")]
    public string? DefaultVersionId { get; init; }

    /// <summary>
    /// The number of principal entities (users, groups, and roles) that the policy is attached to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentCount")]
    public int? AttachmentCount { get; init; }

    /// <summary>
    /// The number of entities (users and roles) for which the policy is used as the permissions boundary. For more information about permissions boundaries, see Permissions boundaries for IAM identities in the IAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PermissionsBoundaryUsageCount")]
    public int? PermissionsBoundaryUsageCount { get; init; }

    /// <summary>
    /// Specifies whether the policy can be attached to an IAM user, group, or role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsAttachable")]
    public bool? IsAttachable { get; init; }

    /// <summary>
    /// A friendly description of the policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The date and time, in ISO 8601 date-time format, when the policy was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateDate")]
    public DateTimeOffset? CreateDate { get; init; }

    /// <summary>
    /// The date and time, in ISO 8601 date-time format, when the policy was last updated. When a policy has only one version, this field contains the date and time when the policy was created. When a policy has more than one version, this field contains the date and time when the most recent policy version was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateDate")]
    public DateTimeOffset? UpdateDate { get; init; }

    /// <summary>
    /// A list containing information about the versions of the policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyVersionList")]
    public IReadOnlyList<PolicyVersion>? PolicyVersionList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ManagedPolicyDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PolicyName.ValueEquals(other.PolicyName)
            && PolicyId.ValueEquals(other.PolicyId)
            && Arn.ValueEquals(other.Arn)
            && Path.ValueEquals(other.Path)
            && DefaultVersionId.ValueEquals(other.DefaultVersionId)
            && AttachmentCount.ValueEquals(other.AttachmentCount)
            && PermissionsBoundaryUsageCount.ValueEquals(other.PermissionsBoundaryUsageCount)
            && IsAttachable.ValueEquals(other.IsAttachable)
            && Description.ValueEquals(other.Description)
            && CreateDate.ValueEquals(other.CreateDate)
            && UpdateDate.ValueEquals(other.UpdateDate)
            && PolicyVersionList.ValueEquals(other.PolicyVersionList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PolicyName);
        hash.AddValue(PolicyId);
        hash.AddValue(Arn);
        hash.AddValue(Path);
        hash.AddValue(DefaultVersionId);
        hash.AddValue(AttachmentCount);
        hash.AddValue(PermissionsBoundaryUsageCount);
        hash.AddValue(IsAttachable);
        hash.AddValue(Description);
        hash.AddValue(CreateDate);
        hash.AddValue(UpdateDate);
        hash.AddValue(PolicyVersionList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
