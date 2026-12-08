using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record GetRoleTemplateVersionResponse
{
    [JsonPropertyName("RoleTemplateVersion")]
    public required RoleTemplateVersion RoleTemplateVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
