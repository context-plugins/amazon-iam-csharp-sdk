using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionDeleteServiceLinkedRoleRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DeleteServiceLinkedRole";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-08";

    /// <summary>
    /// The name of the service-linked role to be deleted.
    /// </summary>
    [JsonPropertyName("RoleName")]
    public required string RoleName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
