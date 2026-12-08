using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Models;

namespace AmazonIam.Models;

public record ActionDeleteUserPermissionsBoundaryRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DeleteUserPermissionsBoundary";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2010-05-08";

    /// <summary>
    /// The name (friendly name, not ARN) of the IAM user from which you want to remove the permissions boundary.
    /// </summary>
    [JsonPropertyName("UserName")]
    public required string UserName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
