using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonIam.Core.Extensions;
using AmazonIam.Core.Models;
using AmazonIam.Models.Enums;

namespace AmazonIam.Models;

public record RoleTemplateVersion
{
    /// <summary>
    /// The Amazon Resource Name (ARN) that identifies the role template. For more information about ARNs, see Amazon Resource Names (ARNs) in the Amazon Web Services General Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemplateArn")]
    public string? TemplateArn { get; init; }

    /// <summary>
    /// The friendly name that identifies the role template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemplateName")]
    public string? TemplateName { get; init; }

    /// <summary>
    /// The identifier of the role template version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemplateVersionId")]
    public string? TemplateVersionId { get; init; }

    /// <summary>
    /// The description of the role template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The major version number of the role template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MajorVersion")]
    public int? MajorVersion { get; init; }

    /// <summary>
    /// The minor version that the service uses by default when you create a role from this template without specifying a minor version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultMinorVersion")]
    public int? DefaultMinorVersion { get; init; }

    /// <summary>
    /// Indicates that the role template is managed by an Amazon Web Services service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedByType")]
    public ManagedByType? ManagedByType { get; init; }

    /// <summary>
    /// The identifier of the Amazon Web Services service that manages the role template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedByValue")]
    public string? ManagedByValue { get; init; }

    /// <summary>
    /// Specifies whether the role template is enabled. When a template is disabled, you cannot create roles from it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The minor version number of this role template version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinorVersion")]
    public int? MinorVersion { get; init; }

    /// <summary>
    /// The pattern that is used to generate the name of a role that is created from this template. The pattern can include @{parameter} placeholders that are replaced with the values you supply in the ReplacementValues parameter of AcquireRole.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleNamePattern")]
    public string? RoleNamePattern { get; init; }

    /// <summary>
    /// The pattern that is used to generate the path of a role that is created from this template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RolePathPattern")]
    public string? RolePathPattern { get; init; }

    /// <summary>
    /// The pattern that is used to generate the description of a role that is created from this template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleDescriptionPattern")]
    public string? RoleDescriptionPattern { get; init; }

    /// <summary>
    /// The trust policy template that grants an entity permission to assume roles that you create from this template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssumeRolePolicyDocumentTemplate")]
    public string? AssumeRolePolicyDocumentTemplate { get; init; }

    /// <summary>
    /// A list of inline policy templates that the service embeds in roles that you create from this template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InlinePolicyTemplates")]
    public IReadOnlyList<InlinePolicy>? InlinePolicyTemplates { get; init; }

    /// <summary>
    /// A list of the ARNs of the managed policies that the service attaches to roles that you create from this template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ManagedPolicyArns")]
    public IReadOnlyList<string>? ManagedPolicyArns { get; init; }

    /// <summary>
    /// The ARN of the policy that sets the permissions boundary for roles that you create from this template. For more information about ARNs, see Amazon Resource Names (ARNs) in the Amazon Web Services General Reference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PermissionBoundaryArn")]
    public string? PermissionBoundaryArn { get; init; }

    /// <summary>
    /// A list of the parameters that are defined for this role template version. You supply values for these parameters when you create a role with AcquireRole.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParametersDefinition")]
    public IReadOnlyList<ParameterDefinition>? ParametersDefinition { get; init; }

    /// <summary>
    /// A list of tag templates that are applied to roles that are created from this template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleTagsTemplate")]
    public IReadOnlyList<TagTemplate>? RoleTagsTemplate { get; init; }

    /// <summary>
    /// The maximum session duration (in seconds) for roles that are created from this template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxSessionDuration")]
    public int? MaxSessionDuration { get; init; }

    /// <summary>
    /// Specifies whether this specific minor version of the role template is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VersionEnabled")]
    public bool? VersionEnabled { get; init; }

    /// <summary>
    /// The date and time, in ISO 8601 date-time format, when the role template version was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTimestamp")]
    public DateTimeOffset? CreateTimestamp { get; init; }

    /// <summary>
    /// The date and time, in ISO 8601 date-time format, when the role template version was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateTimestamp")]
    public DateTimeOffset? UpdateTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RoleTemplateVersion? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TemplateArn.ValueEquals(other.TemplateArn)
            && TemplateName.ValueEquals(other.TemplateName)
            && TemplateVersionId.ValueEquals(other.TemplateVersionId)
            && Description.ValueEquals(other.Description)
            && MajorVersion.ValueEquals(other.MajorVersion)
            && DefaultMinorVersion.ValueEquals(other.DefaultMinorVersion)
            && ManagedByType.ValueEquals(other.ManagedByType)
            && ManagedByValue.ValueEquals(other.ManagedByValue)
            && Enabled.ValueEquals(other.Enabled)
            && MinorVersion.ValueEquals(other.MinorVersion)
            && RoleNamePattern.ValueEquals(other.RoleNamePattern)
            && RolePathPattern.ValueEquals(other.RolePathPattern)
            && RoleDescriptionPattern.ValueEquals(other.RoleDescriptionPattern)
            && AssumeRolePolicyDocumentTemplate.ValueEquals(other.AssumeRolePolicyDocumentTemplate)
            && InlinePolicyTemplates.ValueEquals(other.InlinePolicyTemplates)
            && ManagedPolicyArns.ValueEquals(other.ManagedPolicyArns)
            && PermissionBoundaryArn.ValueEquals(other.PermissionBoundaryArn)
            && ParametersDefinition.ValueEquals(other.ParametersDefinition)
            && RoleTagsTemplate.ValueEquals(other.RoleTagsTemplate)
            && MaxSessionDuration.ValueEquals(other.MaxSessionDuration)
            && VersionEnabled.ValueEquals(other.VersionEnabled)
            && CreateTimestamp.ValueEquals(other.CreateTimestamp)
            && UpdateTimestamp.ValueEquals(other.UpdateTimestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TemplateArn);
        hash.AddValue(TemplateName);
        hash.AddValue(TemplateVersionId);
        hash.AddValue(Description);
        hash.AddValue(MajorVersion);
        hash.AddValue(DefaultMinorVersion);
        hash.AddValue(ManagedByType);
        hash.AddValue(ManagedByValue);
        hash.AddValue(Enabled);
        hash.AddValue(MinorVersion);
        hash.AddValue(RoleNamePattern);
        hash.AddValue(RolePathPattern);
        hash.AddValue(RoleDescriptionPattern);
        hash.AddValue(AssumeRolePolicyDocumentTemplate);
        hash.AddValue(InlinePolicyTemplates);
        hash.AddValue(ManagedPolicyArns);
        hash.AddValue(PermissionBoundaryArn);
        hash.AddValue(ParametersDefinition);
        hash.AddValue(RoleTagsTemplate);
        hash.AddValue(MaxSessionDuration);
        hash.AddValue(VersionEnabled);
        hash.AddValue(CreateTimestamp);
        hash.AddValue(UpdateTimestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
