using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record SourceRoleTemplate
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the role template that the role was created from.
    /// </summary>
    [JsonPropertyName("TemplateArn")]
    public required string TemplateArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The minor version of the role template that was used to create the role.
    /// </summary>
    [JsonPropertyName("TemplateMinorVersion")]
    public required int TemplateMinorVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
