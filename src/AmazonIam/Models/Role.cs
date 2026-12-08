using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record Role
{
    /// <summary>
    /// The path to the role. For more information about paths, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonPropertyName("Path")]
    public required string Path
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The friendly name that identifies the role.
    /// </summary>
    [JsonPropertyName("RoleName")]
    public required string RoleName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The stable and unique string identifying the role. For more information about IDs, see IAM identifiers in the IAM User Guide.
    /// </summary>
    [JsonPropertyName("RoleId")]
    public required string RoleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) specifying the role. For more information about ARNs and how to use them in policies, see IAM identifiers in the IAM User Guide guide.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time, in ISO 8601 date-time format, when the role was created.
    /// </summary>
    [JsonPropertyName("CreateDate")]
    public required DateTimeOffset CreateDate { get; init; }

    /// <summary>
    /// The policy that grants an entity permission to assume the role.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssumeRolePolicyDocument")]
    public string? AssumeRolePolicyDocument { get; init; }

    /// <summary>
    /// A description of the role that you provide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The maximum session duration (in seconds) for the specified role. Anyone who uses the CLI, or API to assume the role can specify the duration using the optional DurationSeconds API parameter or duration-seconds CLI parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxSessionDuration")]
    public int? MaxSessionDuration { get; init; }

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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceRoleTemplate")]
    public SourceRoleTemplate? SourceRoleTemplate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Role? other)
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
            && Description.ValueEquals(other.Description)
            && MaxSessionDuration.ValueEquals(other.MaxSessionDuration)
            && PermissionsBoundary.ValueEquals(other.PermissionsBoundary)
            && Tags.ValueEquals(other.Tags)
            && RoleLastUsed.ValueEquals(other.RoleLastUsed)
            && SourceRoleTemplate.ValueEquals(other.SourceRoleTemplate)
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
        hash.AddValue(Description);
        hash.AddValue(MaxSessionDuration);
        hash.AddValue(PermissionsBoundary);
        hash.AddValue(Tags);
        hash.AddValue(RoleLastUsed);
        hash.AddValue(SourceRoleTemplate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
